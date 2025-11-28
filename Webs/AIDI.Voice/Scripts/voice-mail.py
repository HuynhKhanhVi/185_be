import sys
import regex as re
import json
import os
import subprocess
import io
import tempfile
import speech_recognition as sr
import unicodedata

sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf-8')

class ContextualCorrection:
    def __init__(self):
        self.rules = [
            (r"\bko\b", r"không"),
            (r"\bđc\b", r"được"),
            (r"\bnội dùng\b", r"nội dung"),
            (r"\bnội dủng\b", r"nội dung"),
            (r"\bnội dương\b", r"nội dung"),
            (r"\bnội duong\b", r"nội dung"),
            (r"\bchủ để\b", r"chủ đề"),
            (r"\btiêu để\b", r"tiêu đề"),
            (r"\bgamil\b", r"gmail"),
            (r"\bGmail\b", r"gmail"),
        ]
    def correct(self, text):
        for pat, rep in self.rules:
            text = re.sub(pat, rep, text, flags=re.IGNORECASE)
        return text

context_engine = ContextualCorrection()

def correct_text(text):
    return context_engine.correct(text)

def remove_accents(input_str):
    nfkd_form = unicodedata.normalize('NFKD', input_str)
    only_ascii = ''.join([c for c in nfkd_form if not unicodedata.combining(c)])
    return only_ascii

def preprocess_voice_prefix(text):
    prefix_patterns = [
        r"^\s*tôi\s*muốn\s*gửi\s*gmail\s*(tới|đến)?\s*",
        r"^\s*tôi\s*muốn\s*gửi\s*mail\s*(tới|đến)?\s*",
        r"^\s*gửi\s*gmail\s*(tới|đến)?\s*",
        r"^\s*gửi\s*mail\s*(tới|đến)?\s*",
        r"^\s*gửi\s*tới\s*",
        r"^\s*tới\s*",
    ]
    result = text
    for pat in prefix_patterns:
        result = re.sub(pat, "", result, flags=re.IGNORECASE)
    return result

def preprocess_email_spoken_words(text):
    # Các trường hợp đọc ký tự đặc biệt
    spoken_patterns = [
        (r"\ba còng\b", "@"),
        (r"\ba móc\b", "@"),
        (r"\ba cong\b", "@"),
        (r"\ba vòng\b", "@"),
        (r"\ba móc câu\b", "@"),
        (r"\bacòng\b", "@"),
        (r"\bamóc\b", "@"),
        (r"\bacong\b", "@"),
        (r"\bavòng\b", "@"),
        (r"\bamóccâu\b", "@"),
        (r"\bcòng\b", "@"),
        (r"\bgạch dưới\b", "_"),
        (r"\bgạch ngang\b", "-"),
        (r"\bgạch nối\b", "-"),
        (r"\bchấm\b", "."),
        (r"\bdot\b", "."),
        (r"\bdấu chấm\b", "."),
        (r"\bphẩy\b", ","),
    ]
    for pat, rep in spoken_patterns:
        text = re.sub(pat, rep, text, flags=re.IGNORECASE)
    # Xử lý trường hợp domain bị nói thiếu chấm, ví dụ: "gmail com" => "gmail.com"
    text = re.sub(r"(\w+)\s+com\b", r"\1.com", text, flags=re.IGNORECASE)
    text = re.sub(r"(\w+)\s+vn\b", r"\1.vn", text, flags=re.IGNORECASE)
    text = re.sub(r"(\w+)\s+net\b", r"\1.net", text, flags=re.IGNORECASE)
    text = re.sub(r"(\w+)\s+org\b", r"\1.org", text, flags=re.IGNORECASE)
    text = re.sub(r"(\w+)\s+edu\b", r"\1.edu", text, flags=re.IGNORECASE)
    return text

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
        print(json.dumps({"error": "Convert audio fail", "detail": result.stderr.decode()}, ensure_ascii=False))
        sys.exit(1)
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
        except sr.RequestError as e:
            corrected_text = ""
    if audio_path_wav != audio_path:
        try:
            os.remove(audio_path_wav)
        except Exception:
            pass
    return {"text": corrected_text}

def parse_email_fields(text):
    # Bước 1: Chuẩn hóa các từ đọc thành ký tự
    text = preprocess_email_spoken_words(text)
    # Bước 2: Chuẩn hóa prefix lệnh gửi mail
    text_no_prefix = preprocess_voice_prefix(text)
    # Bước 3: Ghép trường hợp tên nhiều chữ cách ra rồi @domain
    # Cho phép dài đến 8 từ cho tên mail (có thể tăng)
    text_fixed = text_no_prefix
    text_fixed = re.sub(
        r'((?:[\wÀ-ỹ0-9\.\-\_]+[\s\-_]*){1,8})[\s]*@[\s]*([a-zA-Z0-9\.-]+\.[a-zA-Z]{2,})',
        lambda m: remove_accents(''.join(m.group(1).split()).lower()) + "@" + m.group(2).lower(),
        text_fixed,
        flags=re.IGNORECASE
    )
    # Bước 4: Tìm email hợp lệ (bao gồm doanh nghiệp)
    email_pattern = r"([a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,})"
    email_match = re.search(email_pattern, text_fixed)
    to_email = email_match.group(1) if email_match else ""
    # Bước 5: Tìm subject (chủ đề, subject, tiêu đề)
    subject_pattern = r"(?:chủ đề|subject|tiêu đề)\s*(là|:)?\s*([^\n,\.]+?)(?:,|\bnội dung\b|$)"
    subject_match = re.search(subject_pattern, text_fixed, re.IGNORECASE)
    subject = subject_match.group(2).strip() if subject_match else ""
    # Bước 6: Tìm body (nội dung)
    if "nội dung" in text_fixed:
        body = re.split(r"nội dung\s*(là|:)?", text_fixed, flags=re.IGNORECASE)[-1].strip()
    elif subject:
        parts = re.split(r"(?:chủ đề|subject|tiêu đề)\s*(là|:)?\s*" + re.escape(subject), text_fixed, flags=re.IGNORECASE)
        if len(parts) > 1:
            body = parts[-1].strip()
        else:
            body = ""
    else:
        body = text_fixed
    # Bước 7: Loại bỏ email, subject khỏi body nếu bị dư
    if to_email:
        body = body.replace(to_email, "")
    if subject:
        body = body.replace(subject, "")
    body_clean = body.strip(' ,.\n\t')
    body_clean = re.sub(r"^nội dung( là|:)?", "", body_clean, flags=re.IGNORECASE).strip()
    # Nếu không có subject thì tự sinh subject từ body (tối đa 8 từ)
    if not subject:
        subject =  "Không có tiêu đề"
    return {
        "to": to_email,
        "subject": subject,
        "body": body_clean
    }

def main(audio_path):
    try:
        result = transcribe_audio(audio_path)
        email_fields = parse_email_fields(result["text"])
        print(json.dumps(email_fields, ensure_ascii=False))
    except Exception as e:
        print(json.dumps({"error": str(e)}, ensure_ascii=False))
        sys.exit(1)

if __name__ == "__main__":
    if len(sys.argv) < 2:
        print(json.dumps({"error": "Vui lòng cung cấp đường dẫn đến file âm thanh."}, ensure_ascii=False))
        sys.exit(1)
    audio_file_path = sys.argv[1]
    main(audio_file_path)
