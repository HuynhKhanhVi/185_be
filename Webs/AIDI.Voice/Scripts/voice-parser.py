import sys
import regex as re
import json
import os
import subprocess
from datetime import datetime, timedelta
from dateparser.search import search_dates
import io
import tempfile
import speech_recognition as sr
import unicodedata


sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf-8')

class ContextualCorrection:
    def __init__(self):
        self.rules = [
            (r"(\b12h?) chưa\b", r"\1 trưa"),
            (r"chả tiền", r"trả tiền"),
            (r"\bko\b", r"không"),
            (r"\bđc\b", r"được"),
            (r"\bnội dùng\b", r"nội dung"),
            (r"\bnội dủng\b", r"nội dung"),
            (r"\bnội dương\b", r"nội dung"),
            (r"\bnội duong\b", r"nội dung"),
            (r"\btiêu để\b", r"tiêu đề"),
            (r"\bbút lịch\b", r"tạo lịch"),
        ]
    def correct(self, text):
        for pat, rep in self.rules:
            text = re.sub(pat, rep, text, flags=re.IGNORECASE)
        return text

context_engine = ContextualCorrection()

def strip_diacritics(s: str) -> str:
    if not s: return s
    s = s.replace('đ', 'd').replace('Đ', 'D')
    return ''.join(c for c in unicodedata.normalize('NFD', s) if unicodedata.category(c) != 'Mn')

VI_NUMWORD = r"(?:không|một|mốt|hai|ba|bốn|tư|năm|lăm|sáu|bảy|tám|chín|mười|linh|mươi)(?:\s+(?:mươi|linh|mốt|một|hai|ba|bốn|tư|năm|lăm|sáu|bảy|tám|chín))*"

def vi_words_to_int(s: str) -> int:
    """Convert Vietnamese number words (<= 99) to int. E.g. 'hai', 'mười hai', 'hai mươi lăm'."""
    if not s: 
        return 0
    nrm = strip_diacritics(s.lower())
    # normalize common variants
    nrm = re.sub(r"\s+", " ", nrm).strip()
    tokens = nrm.split()

    u = {
        "khong":0, "mot":1, "hai":2, "ba":3, "bon":4, "tu":4,
        "nam":5, "lam":5, "sau":6, "bay":7, "tam":8, "chin":9
    }

    # map accents-removed forms
    def unit(tok):
        return u.get(tok, 0)

    # unify spelling
    tokens = [tok.replace("bai","bay").replace("chin","chin").replace("muoi","muoi") for tok in tokens]
    # 'mười' / 'mươi' -> 'muoi'
    tokens = [("muoi" if tok in ("muoi", "mui") else tok) for tok in tokens]

    # Only units (một..chín/không/sáu...)
    if "muoi" not in tokens:
        if not tokens:
            return 0
        return unit(tokens[0])

    # Has 'muoi' (10s)
    idx = tokens.index("muoi")
    tens = 1 if idx == 0 else unit(tokens[idx-1])  # 'muoi' = 10, 'hai muoi' = 20
    base = tens * 10

    ones_tokens = [t for t in tokens[idx+1:] if t not in ("linh",)]
    if not ones_tokens:
        return base
    x = ones_tokens[0]
    # normalize special endings: mốt (1), lăm (5), tư/bốn (4)
    if x in ("mot", "mot", "mot'"):
        ones = 1
    elif x in ("lam", "nam"):
        ones = 5
    elif x in ("tu", "bon"):
        ones = 4
    else:
        ones = unit(x)
    return base + ones

def normalize_time_range(text):
    """Chỉ chuẩn hóa trường hợp thiếu từ 'đến' giữa 2 mốc giờ, không ảnh hưởng range ngày."""
    return re.sub(
        r"(từ\s+\d{1,2}(?:h| giờ)(?:\s*\d{1,2}(?:p| phút)?)?(?:\s*(?:sáng|chiều|tối|trưa))?)\s+"
        r"(\d{1,2}(?:h| giờ)(?:\s*\d{1,2}(?:p| phút)?)?(?:\s*(?:sáng|chiều|tối|trưa))?\s*ngày)",
        r"\1 đến \2",
        text,
        flags=re.IGNORECASE
    )

def extract_time_range_with_date(text, now):
    """
    Tìm trường hợp 'Từ 9h sáng đến 10h sáng ngày 24 tháng 8 năm 2025'
    Trả về: (start_dt, end_dt, matched_text) hoặc None
    """
    # Hỗ trợ dạng ngày xx/xx hoặc ngày xx tháng xx năm xxxx
    p = r"(?:từ\s*)?(?P<start_h>\d{1,2})(?:h| giờ)?(?:\s*(?P<start_min>\d{1,2})(?:p| phút)?)?(?:\s*(?P<start_per>sáng|chiều|tối|trưa))?\s*(?:đến|-|tới)\s*(?P<end_h>\d{1,2})(?:h| giờ)?(?:\s*(?P<end_min>\d{1,2})(?:p| phút)?)?(?:\s*(?P<end_per>sáng|chiều|tối|trưa))?\s*(?:ngày)?\s*(?P<d>\d{1,2})(?:\s*(?:tháng|háng)\s*(?P<m>\d{1,2}))?(?:\s*(?:năm)\s*(?P<y>\d{4}))?"
    m = re.search(p, text, re.IGNORECASE)
    if m:
        start_h = int(m.group('start_h'))
        start_min = int(m.group('start_min')) if m.group('start_min') else 0
        start_per = m.group('start_per')
        end_h = int(m.group('end_h'))
        end_min = int(m.group('end_min')) if m.group('end_min') else 0
        end_per = m.group('end_per')
        day = int(m.group('d'))
        month = int(m.group('m')) if m.group('m') else now.month
        year = int(m.group('y')) if m.group('y') else now.year

        # Điều chỉnh AM/PM
        start_h = adjust_hour(start_h, start_per)
        end_h = adjust_hour(end_h, end_per)

        start_dt = datetime(year, month, day, start_h, start_min)
        end_dt = datetime(year, month, day, end_h, end_min)
        # Nếu end nhỏ hơn start => sang ngày hôm sau (hiếm, nhưng phòng hờ)
        if end_dt <= start_dt:
            end_dt = end_dt + timedelta(days=1)
        return start_dt, end_dt, m.group(0)
    return None

def correct_text(text):
    return context_engine.correct(text)

def convert_to_wav(input_path):
    ext = os.path.splitext(input_path)[-1].lower()
    if ext == ".wav":
        return input_path
    tmp_wav = tempfile.NamedTemporaryFile(suffix='.wav', delete=False)
    tmp_wav.close()
    cmd = [
        "ffmpeg", "-y", "-i", input_path,
        "-ar", "16000", "-ac", "1", "-f", "wav", tmp_wav.name
    ]
    result = subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.PIPE)
    if result.returncode != 0:
        print(result.stderr.decode())
        raise RuntimeError("Convert audio fail")
    return tmp_wav.name

def transcribe_audio(audio_path):
    audio_path_wav = convert_to_wav(audio_path)
    recognizer = sr.Recognizer()
    with sr.AudioFile(audio_path_wav) as source:
        audio = recognizer.record(source)
        try:
            text = recognizer.recognize_google(audio, language='vi-VN')
            corrected_text = correct_text(text)
        except sr.UnknownValueError:
            corrected_text = ""
            print("Google Speech Recognition không nhận dạng được nội dung.")
        except sr.RequestError as e:
            corrected_text = ""
            print(f"Lỗi Google API: {e}")
    if audio_path_wav != audio_path:
        try:
            os.remove(audio_path_wav)
        except Exception:
            pass
    return {"text": corrected_text}

def adjust_hour(hour, period):
    if not period:
        return hour
    p = period.lower()
    if (p == "chiều" or p == "tối") and hour < 12:
        return hour + 12
    if p == "trưa" and hour == 12:
        return 12
    if p == "sáng" and hour == 12:
        return 0
    return hour

def clean_text(text):
    if not isinstance(text, str):
        return ""
    text = re.sub(r'\s+', ' ', text)
    text = re.sub(r'[,\.]{2,}', ',', text)
    text = re.sub(r'[,\.]$', '', text)
    text = text.strip(' ,.\n\t')
    return text.capitalize() if text else ""

def _weekday_name_to_index():
    return {
        "hai": 0, "ba": 1, "tư": 2, "bốn": 2, "năm": 3, "sáu": 4,
        "bảy": 5, "bẩy": 5, "chủ nhật": 6, "cn": 6
    }

def _next_weekday_from(date_obj, target_weekday):
    """Lấy đúng ngày thứ target_weekday của TUẦN SAU (so với date_obj)."""
    # chuyển về đầu tuần sau (thứ 2 tuần sau)
    start_next_week = (date_obj - timedelta(days=date_obj.weekday())) + timedelta(days=7)
    return start_next_week + timedelta(days=target_weekday)

def find_vietnamese_weekday(text, now=None):
    """
    Hỗ trợ chính xác:
      - 'thứ X tuần sau/tới' => đúng ngày của tuần kế tiếp
      - 'thứ X tuần này' => trong tuần hiện tại (kể cả đã qua)
    """
    weekday_map = _weekday_name_to_index()
    m = re.search(r"thứ\s*(hai|ba|tư|bốn|năm|sáu|bảy|bẩy|chủ nhật|cn)\s*tuần\s*(sau|tới|này)", text, re.IGNORECASE)
    if not m:
        return None
    thu = m.group(1).lower()
    week_type = m.group(2).lower()
    if now is None:
        now = datetime.today()
    target_weekday = weekday_map.get(thu, None)
    if target_weekday is None:
        return None

    if week_type == "này":
        # Trong tuần hiện tại (từ thứ 2..CN), kể cả khi đã qua
        start_of_week = now - timedelta(days=now.weekday())
        ngay = start_of_week + timedelta(days=target_weekday)
    else:  # tuần sau / tới
        ngay = _next_weekday_from(now, target_weekday)

    # Trả datetime start/end mặc định 08:00-17:00
    start_dt = datetime.combine(ngay.date(), datetime.strptime("08:00", "%H:%M").time())
    end_dt = datetime.combine(ngay.date(), datetime.strptime("17:00", "%H:%M").time())
    return (start_dt, end_dt, m.group(0))

def extract_following_date(suffix, now):
    # Chuẩn hóa
    rel = suffix.lower()
    rel = re.sub(r"^\s*[,:\-–—]\s*", "", rel)

    # +N/-N ngày tương đối (MỚI)
    m_rel = re.search(rf"((?:\d+)|(?:{VI_NUMWORD}))\s*ngày\s*(sau|tới|trước)", rel, re.IGNORECASE)
    if m_rel:
        raw_n = m_rel.group(1).strip()
        direction = m_rel.group(2).lower()
        n = int(raw_n) if raw_n.isdigit() else vi_words_to_int(raw_n)
        if direction in ("sau", "tới"):
            return (now + timedelta(days=n)).date()
        else:
            return (now - timedelta(days=n)).date()

    # Các từ khoá tương đối nhanh
    if re.search(r"\bhôm nay\b", rel):
        return now.date()
    if re.search(r"\bngày mai\b", rel):
        return (now + timedelta(days=1)).date()
    if re.search(r"\bngày mốt\b", rel):
        return (now + timedelta(days=2)).date()
    if re.search(r"\bngày kia\b", rel):
        return (now + timedelta(days=3)).date()
    if re.search(r"\bhôm qua\b", rel):
        return (now - timedelta(days=1)).date()

    # Dạng dài: "ngày d (tháng m) (năm y)"
    m = re.search(r"ngày\s*(\d{1,2})\s*(?:tháng|háng)?\s*(\d{1,2})?(?:\s*năm\s*(\d{4}))?", suffix, re.IGNORECASE)
    if m:
        day = int(m.group(1))
        month = int(m.group(2)) if m.group(2) else now.month
        year = int(m.group(3)) if m.group(3) else now.year
        dt = datetime(year, month, day)
        if m.group(3) is None and dt.date() < now.date():
            try:
                dt = datetime(year+1, month, day)
            except Exception:
                pass
        return dt.date()

    # Dạng ngắn d/m(/y)
    m2 = re.search(r"(\d{1,2})/(\d{1,2})(?:/(\d{4}))?", suffix)
    if m2:
        day = int(m2.group(1))
        month = int(m2.group(2))
        year = int(m2.group(3)) if m2.group(3) else now.year
        dt = datetime(year, month, day)
        if m2.group(3) is None and dt.date() < now.date():
            try:
                dt = datetime(year+1, month, day)
            except Exception:
                pass
        return dt.date()

    # Thứ X tuần sau|này|tới
    w = find_vietnamese_weekday(suffix, now)
    if w:
        return w[0].date()

    return None

def parse_half_duration_string(duration_string, now):
    # Hỗ trợ "nửa ngày", "nửa tuần", "nửa tháng", "nửa năm", "rưỡi"
    if "nửa" in duration_string:
        if "ngày" in duration_string:
            return now + timedelta(hours=12)
        if "tuần" in duration_string:
            return now + timedelta(days=3.5)
        if "tháng" in duration_string:
            return now + timedelta(days=15)
        if "năm" in duration_string:
            return now + timedelta(days=182)
    if "rưỡi" in duration_string:
        # Tìm đơn vị trước "rưỡi"
        if "ngày" in duration_string:
            m = re.search(r"(\d+)\s*ngày rưỡi", duration_string)
            if m:
                num = int(m.group(1))
                return now + timedelta(days=num + 0.5)
        if "tuần" in duration_string:
            m = re.search(r"(\d+)\s*tuần rưỡi", duration_string)
            if m:
                num = int(m.group(1))
                return now + timedelta(days=num*7 + 3.5)
        if "tháng" in duration_string:
            m = re.search(r"(\d+)\s*tháng rưỡi", duration_string)
            if m:
                num = int(m.group(1))
                return now + timedelta(days=num*30 + 15)
        if "năm" in duration_string:
            m = re.search(r"(\d+)\s*năm rưỡi", duration_string)
            if m:
                num = int(m.group(1))
                return now.replace(year=now.year + num) + timedelta(days=182)
    return None

def find_explicit_date_string(input_text):
    patterns = [
        r"(?:từ\s+)?ngày\s*\d{1,2}(?:\s*(?:tháng|háng)?\s*\d{0,2})?(?:\s*năm)?(?:\s*\d{0,4})?\s*(?:đến|-|tới)\s*ngày\s*\d{1,2}\s*(?:tháng|háng)?\s*\d{0,2}(?:\s*năm)?(?:\s*\d{0,4})?",
        r"(?:từ\s+)?(\d{1,2})\s*(?:đến|-|tới)\s*(\d{1,2})\s*(?:tháng|háng)\s*(\d{1,2})(?:\s*năm\s*(\d{4}))?",
        r"(ngày\s*\d{1,2}\s*(tháng|háng)?\s*\d{0,2}(?:\s*năm)?(?:\s*\d{0,4})?)",
        r"(\d{1,2}\s*(tháng|háng)\s*\d{1,2}(?:\s*năm)?(?:\s*\d{4})?)",
        r"(ngày\s+\d{1,2}(?:\s+năm)?(?:\s+\d{4})?)",
        r"(\d{1,2}/\d{1,2}(?:/\d{4})?)",
        r"(tháng\s+\d{1,2}\s+ngày\s+\d{1,2}(?:\s+năm)?(?:\s+\d{4})?)",
        r"(thứ\s+[a-zA-ZÀ-ỹ]+(?:\s+tuần\s+(?:này|sau))?)",
        r"(hôm nay|ngày mai|ngày mốt|ngày kia|hôm qua)",
        rf"((?:\d+|{VI_NUMWORD})\s*ngày\s*(?:sau|tới|trước))",  # <<< MỚI
        r"(cả tuần|nguyên tuần|cả tháng|nguyên tháng|cả năm|nguyên năm)",
        r"(\d+\s*(?:tuần|tháng|năm))"
    ]
    for pat in patterns:
        match = re.search(pat, input_text, re.IGNORECASE | re.UNICODE)
        if match:
            raw = match.group(0).strip()
            if re.match(r"\d{1,2}\s*t$", raw, re.IGNORECASE):
                after = input_text[match.end():match.end()+15]
                m2 = re.match(r"háng?\s*\d{1,2}(?:\s*năm\s*\d{4})?", after, re.IGNORECASE)
                if m2:
                    raw += " " + m2.group(0)
            return raw
    return None


def extract_time_range(text):
    pattern = r"(?:từ\s*)?(?P<start_h>\d{1,2})(?:h| giờ)(?:\s*(?P<start_min>\d{1,2})(?:p| phút)?)?(?:\s*(?P<start_period>sáng|chiều|tối|trưa))?\s*(?:đến|-|tới)\s*(?P<end_h>\d{1,2})(?:h| giờ)?(?:\s*(?P<end_min>\d{1,2})(?:p| phút)?)?(?:\s*(?P<end_period>sáng|chiều|tối|trưa))?"
    match = re.search(pattern, text, re.IGNORECASE)
    if not match:
        pattern = r"(?:từ\s*)?(?P<start_h>\d{1,2})(?::(?P<start_min>\d{2}))?(?:\s*(?P<start_period>sáng|chiều|tới|trưa))?\s*(?:đến|-|tới)\s*(?P<end_h>\d{1,2})(?::(?P<end_min>\d{2}))?(?:\s*(?P<end_period>sáng|chiều|tối|trưa))?"
        match = re.search(pattern, text, re.IGNORECASE)

    if not match:
        return None
    
    start_h = int(match.group("start_h")) if match.group("start_h") else None
    start_min = int(match.group("start_min")) if match.group("start_min") else 0
    start_period = match.group("start_period")
    end_h = int(match.group("end_h")) if match.group("end_h") else None
    end_min = int(match.group("end_min")) if match.group("end_min") else 0
    end_period = match.group("end_period")

    if start_h is not None and end_h is not None:
        return start_h, start_min, start_period, end_h, end_min, end_period, match.group(0)
    return None

def extract_time_point(text):
    pattern = r"(?:vào lúc|lúc|khoảng)\s*(?P<h>\d{1,2})(?:h| giờ)?(?:\s*(?P<min>\d{1,2})(?:p| phút)?)?(?:\s*(?P<period>sáng|chiều|tối|trưa))?"
    match = re.search(pattern, text, re.IGNORECASE)
    if not match:
        pattern = r"(?:vào lúc|lúc|khoảng)\s*(?P<h>\d{1,2})(?::(?P<min>\d{2}))?(?:\s*(?P<period>sáng|chiều|tối|trưa))?"
        match = re.search(pattern, text, re.IGNORECASE)

    if not match:
        pattern = r"\b(?P<h>\d{1,2})(?:h| giờ)?(?:\s*(?P<min>\d{1,2})(?:p| phút)?)?(?:\s*(?P<period>sáng|chiều|tối|trưa))?\b"
        match = re.search(pattern, text, re.IGNORECASE)
        if match and match.start() > 0 and text[match.start()-1].isalpha():
            match = None
        if not match:
            pattern = r"\b(?P<h>\d{1,2})(?::(?P<min>\d{2}))?(?:\s*(?P<period>sáng|chiều|tối|trưa))?\b"
            match = re.search(pattern, text, re.IGNORECASE)
            if match and match.start() > 0 and text[match.start()-1].isalpha():
                match = None

    if match:
        h = int(match.group("h")) if match.group("h") else None
        min_val = int(match.group("min")) if match.group("min") else 0
        period = match.group("period")
        if h is not None:
            return h, min_val, period, match.group(0)
    return None

def parse_duration_string(duration_string, now):
    num = int(re.search(r"\d+", duration_string).group(0))
    if "tuần" in duration_string:
        return now + timedelta(weeks=num)
    elif "tháng" in duration_string:
        return now + timedelta(days=num * 30)
    elif "năm" in duration_string:
        return now.replace(year=now.year + num)
    return None

def _safe_date(year, month, day):
    """Tránh lỗi ValueError khi tạo date"""
    try:
        return datetime(year, month, day)
    except ValueError:
        return datetime(year, month, 1)

def parse_date_range_string(range_string, now):
    """
    Cải tiến:
      - Hỗ trợ 'từ 30 đến 2 tháng 9', '30/8 đến 2/9', 'từ 1/1 đến 5/1/2026'
      - Nếu end < start -> bắc qua tháng/năm hợp lý.
    """
    # Case 1: từ ngày d1 ... đến ngày d2 ...
    match = re.search(r"(?:từ\s+)?ngày\s*(\d{1,2})(?:\s*(?:tháng|háng)?\s*(\d{1,2}))?(?:\s*năm\s*(\d{4}))?\s*(?:đến|-|tới)\s*ngày\s*(\d{1,2})(?:\s*(?:tháng|háng)?\s*(\d{1,2}))?(?:\s*năm\s*(\d{4}))?", range_string, re.IGNORECASE)
    if match:
        d1 = int(match.group(1))
        m1 = int(match.group(2)) if match.group(2) else now.month
        y1 = int(match.group(3)) if match.group(3) else now.year

        d2 = int(match.group(4))
        m2 = int(match.group(5)) if match.group(5) else m1
        y2 = int(match.group(6)) if match.group(6) else y1

        start_date = _safe_date(y1, m1, d1).date()
        end_date = _safe_date(y2, m2, d2).date()

        # Nếu không ghi năm và end < start => suy luận bắc qua tháng/năm
        if match.group(6) is None and match.group(3) is None and end_date < start_date:
            # nếu tháng end nhỏ hơn tháng start -> sang năm sau
            if m2 < m1 or (m2 == m1 and d2 < d1):
                y2 = y1 + 1
                end_date = _safe_date(y2, m2, d2).date()
        return start_date, end_date

    # Case 2: "d1 đến d2 tháng m (năm y)"
    match = re.search(r"(?:từ\s+)?(\d{1,2})\s*(?:đến|-|tới)\s*(\d{1,2})\s*(?:tháng|háng)\s*(\d{1,2})(?:\s*năm\s*(\d{4}))?", range_string, re.IGNORECASE)
    if match:
        d1 = int(match.group(1))
        d2 = int(match.group(2))
        month = int(match.group(3))
        year = int(match.group(4)) if match.group(4) else now.year

        start_date = _safe_date(year, month, d1).date()
        end_date = _safe_date(year, month, d2).date()
        if end_date < start_date:
            # bắc qua tháng kế tiếp
            if month == 12:
                end_date = _safe_date(year + 1, 1, d2).date()
            else:
                end_date = _safe_date(year, month + 1, d2).date()
        return start_date, end_date

    # Case 3: "d1/m1 đến d2/m2(/y2?)"
    match = re.search(r"(?:từ\s+)?(\d{1,2})/(\d{1,2})(?:/(\d{4}))?\s*(?:đến|-|tới)\s*(\d{1,2})/(\d{1,2})(?:/(\d{4}))?", range_string, re.IGNORECASE)
    if match:
        d1, m1, y1 = int(match.group(1)), int(match.group(2)), int(match.group(3)) if match.group(3) else now.year
        d2, m2, y2 = int(match.group(4)), int(match.group(5)), int(match.group(6)) if match.group(6) else y1

        start_date = _safe_date(y1, m1, d1).date()
        end_date = _safe_date(y2, m2, d2).date()

        # Nếu không có y2 và end < start -> bắc qua năm sau
        if match.group(6) is None and end_date < start_date:
            if (m2 < m1) or (m2 == m1 and d2 < d1):
                y2 = y1 + 1
                end_date = _safe_date(y2, m2, d2).date()
        return start_date, end_date

         # Trường hợp chỉ có năm ở đầu, ví dụ "2025 đến 9 giờ sáng ngày 29 tháng 7 năm 2025"

    # Nếu chuỗi bắt đầu chỉ chứa năm
    match = re.match(r"^\s*(\d{4})\s*(?:đến|-|tới)", range_string)
    if match:
        y1 = int(match.group(1))
        # Nếu phía sau có ngày/tháng cho end_time, lấy nó cho start_time
        match_end = re.search(r"(\d{1,2})\s*(?:tháng\s*)?(\d{1,2})\s*(?:năm\s*)?(\d{4})?", range_string)
        if match_end:
            d2 = int(match_end.group(1))
            m2 = int(match_end.group(2))
            y2 = int(match_end.group(3)) if match_end.group(3) else y1
            start_date = _safe_date(y1, m2, d2).date()
            end_date = _safe_date(y2, m2, d2).date()
            return start_date, end_date



    return None

def parse_vi_date_fallback(raw, now):
    s = raw.strip().lower()

    date_range = parse_date_range_string(s, now)
    if date_range:
        return date_range[0], date_range[1]

    # ===== Thêm: X ngày sau / X ngày trước =====
    m_ngay_sau = re.search(r"(\d+)\s*ngày\s*(sau|tới)", s)
    if m_ngay_sau:
        num = int(m_ngay_sau.group(1))
        target_date = now + timedelta(days=num)
        return target_date.date(), target_date.date()
    m_ngay_truoc = re.search(r"(\d+)\s*ngày\s*trước", s)
    if m_ngay_truoc:
        num = int(m_ngay_truoc.group(1))
        target_date = now - timedelta(days=num)
        return target_date.date(), target_date.date()

    # +N/-N ngày (BẰNG CHỮ)  <<< MỚI
    m_word = re.search(rf"({VI_NUMWORD})\s*ngày\s*(sau|tới|trước)", s, re.IGNORECASE)
    if m_word:
        num = vi_words_to_int(m_word.group(1))
        direction = m_word.group(2).lower()
        delta = timedelta(days=num)
        target = now + delta if direction in ("sau","tới") else now - delta
        return target.date(), target.date()

    if "cả tuần" in s or "nguyên tuần" in s:
        start_of_week = now - timedelta(days=now.weekday())
        return start_of_week.date(), (start_of_week + timedelta(days=6)).date()
    if "cả tháng" in s or "nguyên tháng" in s:
        start_of_month = now.replace(day=1)
        end_of_month = (start_of_month + timedelta(days=32)).replace(day=1) - timedelta(days=1)
        return start_of_month.date(), end_of_month.date()
    if "cả năm" in s or "nguyên năm" in s:
        start_of_year = now.replace(month=1, day=1)
        end_of_year = now.replace(month=12, day=31)
        return start_of_year.date(), end_of_year.date()

    duration_match = re.search(r"(\d+)\s*(tuần|tháng|năm)", s, re.IGNORECASE)
    if duration_match:
        return now.date(), parse_duration_string(duration_match.group(0), now).date()

    if "hôm nay" in s: return now.date(), now.date()
    if "ngày mai" in s: return (now + timedelta(days=1)).date(), (now + timedelta(days=1)).date()
    if "ngày mốt" in s: return (now + timedelta(days=2)).date(), (now + timedelta(days=2)).date()
    if "ngày kia" in s: return (now + timedelta(days=3)).date(), (now + timedelta(days=3)).date()
    if "hôm qua" in s: return (now - timedelta(days=1)).date(), (now - timedelta(days=1)).date()

    # Thêm: thứ X tuần sau / này
    w = find_vietnamese_weekday(s, now)
    if w:
        return w[0].date(), w[1].date()

    # Các dạng ngày còn lại:
    m = re.search(r"(?:ngày\s*)?(\d{1,2})\s*(?:tháng|háng)\s*(\d{1,2})(?:\s*năm\s*(\d{4}))?", raw, re.IGNORECASE)
    if m:
        day = int(m.group(1)); month = int(m.group(2)); year = int(m.group(3)) if m.group(3) else now.year
        dt = datetime(year, month, day)
        # Nếu KHÔNG có năm và ngày đã qua -> mặc định năm sau
        if m.group(3) is None and dt.date() < now.date():
            try: dt = datetime(year+1, month, day)
            except Exception: pass
        return dt.date(), dt.date()

    m = re.search(r"(\d{1,2})/(\d{1,2})(?:/(\d{4}))?", raw)
    if m:
        day = int(m.group(1)); month = int(m.group(2)); year = int(m.group(3)) if m.group(3) else now.year
        dt = datetime(year, month, day)
        if m.group(3) is None and dt.date() < now.date():
            try: dt = datetime(year+1, month, day)
            except Exception: pass
        return dt.date(), dt.date()

    return None, None

def extract_full_datetime_range(text, now):
    time_part = r"(?P<{p}_h>\d{{1,2}})(?:h| giờ)?(?:\s*(?P<{p}_min>\d{{1,2}})(?:p| phút)?)?(?:\s*(?P<{p}_period>sáng|chiều|tối|trưa))?"
    date_part = r"ngày\s*(?P<{p}_d>\d{{1,2}})(?:\s*(?:/|tháng|háng)\s*(?P<{p}_m>\d{{1,2}}))?(?:\s*(?:/|năm)\s*(?P<{p}_y>\d{{4}}))?"

    pattern_template = r"(?:từ\s+)?{start_time}\s+{start_date}\s+(?:đến|-|tới)\s+{end_time}\s+{end_date}"
    pattern_str = pattern_template.format(
        start_time=time_part.format(p='start'),
        start_date=date_part.format(p='start'),
        end_time=time_part.format(p='end'),
        end_date=date_part.format(p='end')
    )
    
    match = re.search(pattern_str, text, re.IGNORECASE)
    if not match:
        return None

    data = match.groupdict()
    
    try:
        end_y = int(data.get('end_y') or now.year)
        start_y = int(data.get('start_y') or end_y)
        end_m = int(data.get('end_m') or now.month)
        start_m = int(data.get('start_m') or end_m)
        start_h = adjust_hour(int(data['start_h']), data.get('start_period'))
        start_min = int(data.get('start_min') or 0)
        start_dt = datetime(start_y, start_m, int(data['start_d']), start_h, start_min)
        end_h = adjust_hour(int(data['end_h']), data.get('end_period'))
        end_min = int(data.get('end_min') or 0)
        end_dt = datetime(end_y, end_m, int(data['end_d']), end_h, end_min)
        
        if end_dt < start_dt:
            # nếu kết thúc nhỏ hơn bắt đầu -> cộng 1 ngày (trường hợp hiếm)
            end_dt += timedelta(days=1)
        return start_dt, end_dt, match.group(0)
    except (ValueError, TypeError):
        return None

def remove_time_date_phrases(text):
    patterns = [
        r"(?:từ\s+)?ngày\s*\d{1,2}(?:\s*(?:tháng|háng)?\s*\d{0,2})?(?:\s*năm)?(?:\s*\d{0,4})?\s*(?:đến|-|tới)\s*ngày\s*\d{1,2}\s*(?:tháng|háng)?\s*\d{0,2}(?:\s*năm)?(?:\s*\d{0,4})?",
        r"(?:từ\s+)?\d{1,2}\s*(?:đến|-|tới)\s*\d{1,2}\s*(?:tháng|háng)\s*\d{1,2}(?:\s*năm\s*\d{4})?",
        r"(cả tuần|nguyên tuần|cả tháng|nguyên tháng|cả năm|nguyên năm)",
        r"(\d+\s*(?:tuần|tháng|năm))",
        r"(\d+\s*ngày\s*(?:sau|tới|trước)?)",   # MỚI
        r"ngày\s*\d{1,2}(?:\s*(?:tháng|háng)?\s*\d{0,2}(?:\s*năm)?(?:\s*\d{0,4})?)?",
        r"\d{1,2}\s*(?:tháng|háng)\s*\d{1,2}(?:\s*năm)?(?:\s*\d{4})?",
        r"ngày\s+\d{1,2}(?:\s+năm)?(?:\s+\d{4})?",
        r"\d{1,2}/\d{1,2}(?:/\d{4})?",
        r"tháng\s+\d{1,2}\s+ngày\s+\d{1,2}(?:\s+năm)?(?:\s+\d{4})?",
        r"\d{1,2}\s*háng", r"\d{1,2}\s*tháng", r"\d{1,2}\s*\d{1,2}\s*\d{4}",
        r"\d{1,2}\s*\d{1,2}", r"\d{4}",
        r"thứ\s+[a-zA-ZÀ-ỹ]+(?:\s+tuần\s+(?:này|sau))?",
        r"hôm nay|ngày mai|ngày mốt|ngày kia|hôm qua",
        r"(?:vào lúc|lúc|từ|đến|tới|khoảng|và)\s*\d{1,2}(?:h| giờ)?(?:\s*\d{1,2}(?:p| phút)?)?(?:\s*(?:giờ)?\s*(sáng|chiều|tối|trưa))?",
        r"(?:vào lúc|lúc|từ|đến|tới|khoảng|và)\s*\d{1,2}:\d{2}",
        r"(?:vào lúc|lúc|từ|đến|tới|khoảng|và)\s*\d{1,2}",
        r"\d{1,2}h(?:\d{1,2}p?)?", r"\d{1,2}:\d{2}",
        r"cả ngày|nguyên ngày",
        rf"((?:\d+|{VI_NUMWORD})\s*ngày\s*(?:sau|tới|trước)?)",
    ]
    for pat in patterns:
        text = re.sub(pat, " ", text, flags=re.IGNORECASE)
    return text

def clean_title_more(title):
    patterns = [
        r"ngày\s*\d{1,2}", r"háng\s*\d{1,2}", r"tháng\s*\d{1,2}",
        r"năm\s*\d{4}", r"\d{1,2}\s*háng", r"\d{1,2}\s*tháng",
        r"\d{1,2}/\d{1,2}(?:/\d{4})?", r"\d{1,2}\s*\d{1,2}\s*\d{4}",
        r"\d{1,2}\s*\d{1,2}", r"\d{4}", r"\s+\d{1,4}$",
        r"(cả tuần|nguyên tuần|cả tháng|nguyên tháng|cả năm|nguyên năm)",
        r"(\d+\s*(?:tuần|tháng|năm))",
        r"(\d+\s*ngày\s*(?:sau|tới|trước)?)",
        rf"((?:\d+|{VI_NUMWORD})\s*ngày\s*(?:sau|tới|trước)?)",  # MỚI
    ]
    for pat in patterns:
        title = re.sub(pat, " ", title, flags=re.IGNORECASE)
    title = re.sub(r"(ngày|tháng|năm)\s*$", "", title, flags=re.IGNORECASE)
    title = re.sub(r'\s+', ' ', title)
    return title.capitalize().strip(' ,.\n\t')


def autocorrect_hop(title, description):
    hop_context = ["dự án", "báo cáo", "team", "nhóm", "phòng họp", "online", "zoom", "meeting", "giao ban", "tổng kết", "giám đốc", "leader", "hội ý", "thảo luận"]
    hoc_in_title = re.search(r"\bhọc\b", title.lower())
    hoc_in_desc = re.search(r"\bhọc\b", description.lower())
    if (hoc_in_title or hoc_in_desc):
        context_text = (title + " " + description).lower()
        if any(kw in context_text for kw in hop_context):
            title = re.sub(r"\bhọc\b", "Họp", title, flags=re.IGNORECASE)
            description = re.sub(r"\bhọc\b", "họp", description, flags=re.IGNORECASE)
    return title, description

def classify_event(title, description):
    text = (title + " " + description).lower().strip()
    norm = strip_diacritics(text)

    meeting_keywords = [
        "họp", "hop", "meeting", "mtg", "phòng họp", "phong hop", "zoom", "teams",
        "giao ban", "trao đổi", "trao doi", "thảo luận", "thao luan", "báo cáo",
        "bao cao", "hội ý", "hoi y", "sprint", "retro", "standup", "team", "nhóm", "nhom"
    ]
    work_keywords = [
        "công tác", "cong tac", "làm việc với", "lam viec voi", "làm việc tại",
        "lam viec tai", "đi công tác", "di cong tac"
    ]
    study_keywords = [
        "học", "hoc", "training", "đào tạo", "dao tao", "lecture", "class", "ôn tập",
        "on tap", "bài", "bai", "giảng", "giang", "môn", "mon", "lớp", "lop",
        "sinh viên", "sinh vien", "giáo viên", "giao vien", "thi", "kiểm tra", "kiem tra"
    ]

     # Ưu tiên Họp trước
    if any(k in text or k in norm for k in meeting_keywords):
        return 0  # Họp

    if any(k in text or k in norm for k in work_keywords):
        return 1  # Công tác/Công việc

    if any(k in text or k in norm for k in study_keywords):
        return 2  # Học/Khác

    return 2

def update_time_from_title(title, now, start_time, end_time):
    lower = title.lower()
    mapping = [("sáng mai", 1, "08:00", "09:00"), ("chiều mai", 1, "14:00", "15:00"), ("tối mai", 1, "19:00", "20:00"),
               ("sáng hôm nay", 0, "08:00", "09:00"), ("chiều hôm nay", 0, "14:00", "15:00"), ("tối hôm nay", 0, "19:00", "20:00")]
    for phrase, day_add, h_start, h_end in mapping:
        if phrase in lower:
            new_date = now + timedelta(days=day_add)
            new_start = datetime.combine(new_date.date(), datetime.strptime(h_start, "%H:%M").time())
            new_end = datetime.combine(new_date.date(), datetime.strptime(h_end, "%H:%M").time())
            title = re.sub(phrase, '', title, flags=re.IGNORECASE).strip()
            return title, new_start, new_end
    for phrase, day_add in [("hôm nay", 0), ("ngày mai", 1), ("ngày mốt", 2), ("ngày kia", 3)]:
        if phrase in lower and start_time.time() == datetime.min.time() and end_time.time() == datetime.max.time():
            new_date = now + timedelta(days=day_add)
            new_start = datetime.combine(new_date.date(), datetime.strptime("08:00", "%H:%M").time())
            new_end = datetime.combine(new_date.date(), datetime.strptime("17:00", "%H:%M").time())
            title = re.sub(phrase, '', title, flags=re.IGNORECASE).strip()
            return title, new_start, new_end
    return title, start_time, end_time

def parse_datetime(text, now=None):
    if now is None:
        now = datetime.today()

    original_text = text
    text = correct_text(text)
    final_start_datetime = None
    final_end_datetime = None
    raw_time_text = ""
    text_processed = text
    title, description = "", ""
    event_type = 2

    # ==== Case đặc biệt: từ Xh đến Yh ngày ... ====
    spec_case = extract_time_range_with_date(text, now)
    if spec_case:
        final_start_datetime, final_end_datetime, raw_time_text = spec_case
        text_processed = text.replace(raw_time_text, " ", 1).strip()
    else:
        # ==== Full datetime range ====
        full_range_info = extract_full_datetime_range(text, now)
        if full_range_info:
            final_start_datetime, final_end_datetime, raw_time_text = full_range_info
            text_processed = text.replace(raw_time_text, " ", 1).strip()
        else:
            event_start_date = None
            event_end_date = None
            raw_date_text = None

            # --- Thứ X tuần sau/này ---
            weekday_res = find_vietnamese_weekday(text, now)
            if weekday_res:
                final_start_datetime, final_end_datetime, raw_date_text = weekday_res
                event_start_date = final_start_datetime.date()
                event_end_date = final_end_datetime.date()

            # --- Chuỗi ngày ---
            date_string_candidate = find_explicit_date_string(text)
            if date_string_candidate:
                if raw_date_text is None or date_string_candidate not in raw_date_text:
                    parsed = parse_vi_date_fallback(date_string_candidate, now)
                    if parsed and parsed[0]:
                        start_date_parsed, end_date_parsed = parsed
                        event_start_date = start_date_parsed
                        event_end_date = end_date_parsed if end_date_parsed else start_date_parsed
                        raw_date_text = date_string_candidate

            text_wo_date = text
            if raw_date_text:
                text_wo_date = re.sub(re.escape(raw_date_text), ' ', text, flags=re.IGNORECASE, count=1).strip()
            if not event_start_date: event_start_date = now.date()
            if not event_end_date: event_end_date = event_start_date

            # ==== Giờ ====
            start_time_obj = None
            end_time_obj = None
            raw_time_text_only = None

            all_day_match = re.search(r"(cả ngày|nguyên ngày)", text_wo_date, re.IGNORECASE)
            if all_day_match:
                start_time_obj = datetime.min.time()
                end_time_obj = datetime.max.time()
                raw_time_text_only = all_day_match.group(0)
            else:
                text_for_range = normalize_time_range(text_wo_date)
                range_info = extract_time_range(text_for_range)
                if not range_info:
                    range_info = extract_time_range(text_wo_date)
                if range_info:
                    h1, m1, per1, h2, m2, per2, raw_time_text_only = range_info
                    idx = text_wo_date.lower().find(raw_time_text_only.lower())
                    suffix = text_wo_date[idx + len(raw_time_text_only):] if idx != -1 else ""
                    event_date_follow = extract_following_date(suffix, now)
                    if event_date_follow:
                        event_start_date = event_end_date = event_date_follow
                    start_hour = adjust_hour(h1, per1)
                    end_hour = adjust_hour(h2, per2)
                    start_time_obj = datetime.strptime(f"{start_hour:02d}:{m1:02d}", "%H:%M").time()
                    end_time_obj = datetime.strptime(f"{end_hour:02d}:{m2:02d}", "%H:%M").time()
                else:
                    point_info = extract_time_point(text_wo_date)
                    if point_info:
                        h, m, per, raw_time_text_only = point_info
                        idx = text_wo_date.lower().find(raw_time_text_only.lower())
                        suffix = text_wo_date[idx + len(raw_time_text_only):] if idx != -1 else ""
                        event_date_follow = extract_following_date(suffix, now)
                        if event_date_follow:
                            event_start_date = event_end_date = event_date_follow
                        start_hour = adjust_hour(h, per)
                        start_time_obj = datetime.strptime(f"{start_hour:02d}:{m:02d}", "%H:%M").time()
                        end_time_obj = (datetime.combine(event_start_date, start_time_obj) + timedelta(hours=1)).time()

            # Nếu không có giờ => set mặc định
            if not start_time_obj:
                start_time_obj = datetime.strptime("08:00", "%H:%M").time()
                end_time_obj = datetime.strptime("17:00", "%H:%M").time()

            final_start_datetime = datetime.combine(event_start_date, start_time_obj)
            final_end_datetime = datetime.combine(event_end_date, end_time_obj)
            if final_end_datetime < final_start_datetime:
                final_end_datetime += timedelta(days=1)

    # ==== Tách title/description ====
    text_processed = remove_time_date_phrases(text_processed)
    text_processed = re.sub(r"^(tôi\s*(muốn|cần)?\s*)?(thêm|tạo|đặt|book)?\s*lịch\s*(với)?\s*", "", text_processed, flags=re.IGNORECASE).strip()
    text_processed = re.sub(r"\b(vào|lúc|từ|đến|khoảng|và)\b\s*$", "", text_processed, flags=re.IGNORECASE).strip()

    tieu_de_keywords = r"(?:tiêu\s*đề|tiêu\s*để)"
    noi_dung_keywords = r"(?:nội\s*dung|nội\s*dùng|nội\s*dủng|nội\s*dương|nội\s*duong)"

    match_td = re.search(fr"{tieu_de_keywords}\s*(?:là|:)?\s*", text_processed, re.IGNORECASE)
    match_nd = re.search(fr"{noi_dung_keywords}\s*(?:là|:)?\s*", text_processed, re.IGNORECASE)

    if match_td and match_nd:
        if match_td.start() < match_nd.start():
            title = clean_text(text_processed[match_td.end():match_nd.start()])
            description = clean_text(text_processed[match_nd.end():])
        else:
            description = clean_text(text_processed[match_nd.end():match_td.start()])
            title = clean_text(text_processed[match_td.end():])
    elif match_td:
        title = clean_text(text_processed[match_td.end():])
        description = clean_text(text_processed[:match_td.start()])
    elif match_nd:
        description = clean_text(text_processed[match_nd.end():])
        title = clean_text(text_processed[:match_nd.start()])
    else:
        title = clean_text(text_processed)
        description = ""

    title = clean_title_more(title)
    if title and description and title.lower().strip() == description.lower().strip():
        description = ""
    if not title and description:
        title = description
        description = ""
    if not title:
        title = "Không rõ"

    title, description = autocorrect_hop(title, description)
    if final_start_datetime and final_end_datetime:
        title, final_start_datetime, final_end_datetime = update_time_from_title(title, now, final_start_datetime, final_end_datetime)
    event_type = classify_event(title, description)

    return {
        "title": title,
        "description": description,
        "start_time": final_start_datetime.isoformat() if final_start_datetime else None,
        "end_time": final_end_datetime.isoformat() if final_end_datetime else None,
        "raw_time_text": raw_time_text,
        "type": event_type,
        "original_text": original_text
    }

def main(audio_path):
    result = transcribe_audio(audio_path)
    with open("voice_raw.txt", "w", encoding="utf-8") as f:
        f.write(result["text"])
    parsed = parse_datetime(result["text"])
    
    print(json.dumps(parsed, ensure_ascii=False))

if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("Usage: python voice_parser.py <path_to_audio_file>")
        sys.exit(1)
    audio_file_path = sys.argv[1]
    main(audio_file_path)
