using System;
using System.IO;
using OpenCvSharp;

namespace AIDI.Core.Utils
{
    public static class SignatureCompareUtil
    {
        // ========================= Options & Results =========================

        public enum AlignMode
        {
            Euclidean,  // translation + rotation + uniform scale
            Affine,     // translation + rotation + scale + shear
            Homography  // projective (hiếm khi cần cho chữ ký)
        }

        /// <summary>
        /// Cách tính điểm chính.
        /// </summary>
        public enum PrimaryScoreMode
        {
            PixelMatch,   // ❗ So khớp từng pixel sau khi chuẩn hoá cùng kích thước
            Min,          // min(coverA, coverB)
            Mean,         // (coverA + coverB)/2
            Harmonic,     // 2ab/(a+b)
            Max,          // max(coverA, coverB)
            TolerantDice, // Dice trên mask dãn nở
            ShapeDice     // Dice trên viền (hình dáng) dãn nở
        }

        public sealed class SignatureCompareOptions
        {
            // --- Quyết định PASS ---
            public double Threshold { get; set; } = 0.04;          // mặc định 40%
            public int ToleranceRadius { get; set; } = 4;          // dùng cho các mode có dung sai
            public bool AutoTolerance { get; set; } = true;        // auto radius theo bề dày nét
            public bool UseStrictMinScore { get; set; } = true;

            // --- PixelMatch options ---
            /// <summary>
            /// Nếu true: so khớp pixel CHỈ trên vùng hợp (union) nét của 2 ảnh → bản chất là IoU theo pixel.
            /// Nếu false: so khớp trên toàn canvas (nền trùng nhau tính vào tỷ lệ).
            /// </summary>
            public bool PixelMatchOnUnion { get; set; } = true;

            // --- Chuẩn hoá cùng kích thước ---
            public int CanvasSize { get; set; } = 512;  // 2 ảnh được đưa về cùng canvas vuông
            public double FitRatio { get; set; } = 0.75;

            // --- Căn chỉnh ---
            public AlignMode AlignMode { get; set; } = AlignMode.Affine;

            // --- Overlay ---
            public bool SaveOverlay { get; set; } = true;

            // --- Cổng phụ (tuỳ chọn) ---
            public bool UseMetricGates { get; set; } = false;
            public double MinDice { get; set; } = 0.50;
            public double MaxChamfer { get; set; } = 2.0;
            public double MaxMatchShapes { get; set; } = 0.04;

            // --- Mode chính (mặc định PixelMatch) ---
            public PrimaryScoreMode ScoreMode { get; set; } = PrimaryScoreMode.PixelMatch;
        }

        public sealed class SignatureMatchResult
        {
            public double CoverA { get; set; }
            public double CoverB { get; set; }
            public double Score { get; set; }
            public double Threshold { get; set; }
            public int ToleranceRadius { get; set; }

            // Metrics tham khảo
            public double SSIM { get; set; }
            public double Dice { get; set; }
            public double IoU { get; set; }
            public double Chamfer { get; set; }
            public double MatchShapes { get; set; }

            public bool DiceGateOk { get; set; }
            public bool ChamferGateOk { get; set; }
            public bool MatchShapesGateOk { get; set; }

            public bool Pass { get; set; }
            public string? OverlayPath { get; set; }
        }

        // ========================= PUBLIC API =========================
        // ---- Base64 overloads ----

        /// <summary>
        /// Nhận 2 ảnh Base64, chuẩn hoá cùng kích thước, so khớp pixel và trả điểm.
        /// </summary>
        public static SignatureMatchResult CompareBase64(
            string base64A,
            string base64B,
            double threshold,
            int toleranceRadius = 6,
            string? overlayOutPath = null)
        {
            var opts = new SignatureCompareOptions
            {
                Threshold = threshold,
                ToleranceRadius = toleranceRadius,
                AutoTolerance = true,
                SaveOverlay = !string.IsNullOrWhiteSpace(overlayOutPath),
                ScoreMode = PrimaryScoreMode.PixelMatch
            };
            return CompareBase64(base64A, base64B, opts, overlayOutPath);
        }

        public static SignatureMatchResult CompareBase64(
            string base64A,
            string base64B,
            SignatureCompareOptions? options = null,
            string? overlayOutPath = null)
        {
            if (string.IsNullOrWhiteSpace(base64A)) throw new ArgumentException("base64A is null or empty");
            if (string.IsNullOrWhiteSpace(base64B)) throw new ArgumentException("base64B is null or empty");

            var opt = options ?? new SignatureCompareOptions();
            if (!opt.AutoTolerance && opt.ToleranceRadius <= 0) opt.AutoTolerance = true;
            if (!opt.AutoTolerance) opt.ToleranceRadius = Math.Max(1, opt.ToleranceRadius);

            using var A = PreprocessToCanvasBase64(base64A, opt.CanvasSize, opt.FitRatio); // cùng kích thước
            using var B0 = PreprocessToCanvasBase64(base64B, opt.CanvasSize, opt.FitRatio);
            using var B = AlignTo(A, B0, ToMotionType(opt.AlignMode)); // căn chỉnh để lệch tịnh tiến/quay nhỏ

            return Evaluate(A, B, opt, overlayOutPath);
        }

        // ---- File overloads (back-compat) ----

        public static SignatureMatchResult CompareFiles(
            string pathA,
            string pathB,
            double threshold,
            int toleranceRadius = 6,
            string? overlayOutPath = null)
        {
            var opts = new SignatureCompareOptions
            {
                Threshold = threshold,
                ToleranceRadius = toleranceRadius,
                AutoTolerance = true,
                SaveOverlay = !string.IsNullOrWhiteSpace(overlayOutPath),
                ScoreMode = PrimaryScoreMode.PixelMatch
            };
            return CompareFiles(pathA, pathB, opts, overlayOutPath);
        }

        public static SignatureMatchResult CompareFiles(
            string pathA,
            string pathB,
            SignatureCompareOptions? options = null,
            string? overlayOutPath = null)
        {
            if (!File.Exists(pathA)) throw new FileNotFoundException("Signature A not found", pathA);
            if (!File.Exists(pathB)) throw new FileNotFoundException("Signature B not found", pathB);

            var opt = options ?? new SignatureCompareOptions();
            if (!opt.AutoTolerance && opt.ToleranceRadius <= 0) opt.AutoTolerance = true;
            if (!opt.AutoTolerance) opt.ToleranceRadius = Math.Max(1, opt.ToleranceRadius);

            using var A = PreprocessToCanvas(pathA, opt.CanvasSize, opt.FitRatio); // cùng kích thước
            using var B0 = PreprocessToCanvas(pathB, opt.CanvasSize, opt.FitRatio);
            using var B = AlignTo(A, B0, ToMotionType(opt.AlignMode));

            return Evaluate(A, B, opt, overlayOutPath);
        }

        // ========================= CORE EVALUATION =========================

        private static SignatureMatchResult Evaluate(Mat A, Mat B, SignatureCompareOptions opt, string? overlayOutPath)
        {
            // Secondary metrics (tham khảo)
            var (dice, iou) = ComputeDiceIoU(A, B);
            double ssim = ComputeSSIM(A, B);
            double chamfer = ComputeSymmetricChamfer(A, B);
            double mshape = ComputeMatchShapes(A, B);

            // Tolerance radius cho các mode có dung sai
            int tolR = opt.AutoTolerance ? EstimateToleranceRadiusAuto(A, B) : opt.ToleranceRadius;

            // Tolerant overlap (mask vùng nét)
            var (coverA, coverB, scoreMin, scoreMax) = ComputeTolerantOverlapStrict(A, B, tolR);

            // Điểm chính
            double score = opt.ScoreMode switch
            {
                PrimaryScoreMode.PixelMatch => ComputePixelMatch(A, B, opt.PixelMatchOnUnion),
                PrimaryScoreMode.Min => scoreMin,
                PrimaryScoreMode.Max => scoreMax,
                PrimaryScoreMode.Mean => 0.5 * (coverA + coverB),
                PrimaryScoreMode.Harmonic => (coverA + coverB > 0) ? (2.0 * coverA * coverB) / (coverA + coverB) : 0.0,
                PrimaryScoreMode.TolerantDice => ComputeTolerantDice(A, B, tolR),
                PrimaryScoreMode.ShapeDice => ComputeShapeDice(A, B, tolR),
                _ => scoreMin
            };

            // Overlay
            string? finalOverlayPath = null;
            if (opt.SaveOverlay && !string.IsNullOrWhiteSpace(overlayOutPath))
            {
                var dir = Path.GetDirectoryName(overlayOutPath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                using var overlay = BuildOverlay(A, B);
                Cv2.ImWrite(overlayOutPath, overlay);
                finalOverlayPath = overlayOutPath;
            }

            // Gates (nếu bật)
            bool diceOk = !opt.UseMetricGates || dice >= opt.MinDice;
            bool chamferOk = !opt.UseMetricGates || chamfer <= opt.MaxChamfer;
            bool mshapeOk = !opt.UseMetricGates || mshape <= opt.MaxMatchShapes;

            bool pass = score >= opt.Threshold && diceOk && chamferOk && mshapeOk;

            return new SignatureMatchResult
            {
                Threshold = opt.Threshold,
                ToleranceRadius = tolR,
                CoverA = coverA,
                CoverB = coverB,
                Score = score,
                SSIM = ssim,
                Dice = dice,
                IoU = iou,
                Chamfer = chamfer,
                MatchShapes = mshape,
                DiceGateOk = diceOk,
                ChamferGateOk = chamferOk,
                MatchShapesGateOk = mshapeOk,
                Pass = pass,
                OverlayPath = finalOverlayPath
            };
        }

        // ========================= IMPLEMENTATION =========================

        // --- PixelMatch: so sánh từng pixel ---
        private static double ComputePixelMatch(Mat A, Mat B, bool onUnion)
        {
            using var A_ = new Mat(); using var B_ = new Mat();
            Cv2.Threshold(A, A_, 0, 255, ThresholdTypes.Binary);   // nét = 255, nền = 0
            Cv2.Threshold(B, B_, 0, 255, ThresholdTypes.Binary);

            // mask đánh giá
            int total;
            using var mask = new Mat(A_.Size(), MatType.CV_8UC1);
            if (onUnion)
            {
                Cv2.BitwiseOr(A_, B_, mask);                   // chỉ tính nơi có nét ở 1 trong 2 ảnh
                total = Cv2.CountNonZero(mask);
                if (total == 0) return 1.0;                    // cả hai đều trống → coi như trùng
            }
            else
            {
                mask.SetTo(255);                               // toàn bộ canvas
                total = A_.Rows * A_.Cols;
            }

            using var diff = new Mat(); Cv2.BitwiseXor(A_, B_, diff);   // 0 = giống nhau, 255 = khác
            using var eq = new Mat(); Cv2.BitwiseNot(diff, eq);       // 255 = giống nhau
            using var eqInMask = new Mat(); Cv2.BitwiseAnd(eq, mask, eqInMask);

            int matched = Cv2.CountNonZero(eqInMask);
            return matched / (double)total;                     // tỷ lệ khớp pixel
        }

        // --- Base64 decode & preprocess (đưa về cùng kích thước canvas) ---
        private static Mat PreprocessToCanvasBase64(string base64, int canvas, double fitRatio)
        {
            var bytes = DecodeBase64Image(base64);
            using var src = Cv2.ImDecode(bytes, ImreadModes.Grayscale);
            if (src.Empty()) throw new Exception("Cannot decode base64 image");
            return PreprocessFromGray(src, canvas, fitRatio);
        }

        private static byte[] DecodeBase64Image(string base64)
        {
            string s = base64.Trim();
            int comma = s.IndexOf(',');
            if (comma >= 0 && s[..comma].Contains("base64", StringComparison.OrdinalIgnoreCase))
                s = s[(comma + 1)..];

            s = s.Replace('-', '+').Replace('_', '/');
            int pad = 4 - (s.Length % 4);
            if (pad is > 0 and < 4) s = s + new string('=', pad);

            return Convert.FromBase64String(s);
        }

        private static Mat PreprocessToCanvas(string path, int canvas, double fitRatio)
        {
            using var src = Cv2.ImRead(path, ImreadModes.Grayscale);
            if (src.Empty()) throw new Exception("Cannot read image: " + path);
            return PreprocessFromGray(src, canvas, fitRatio);
        }

        /// <summary>
        /// Nhị phân hoá, cắt bbox hợp nhất nét, scale vào canvas vuông và căn giữa.
        /// Hai ảnh đầu vào sau bước này có CÙNG kích thước (canvas x canvas).
        /// </summary>
        private static Mat PreprocessFromGray(Mat srcGray, int canvas, double fitRatio)
        {
            using var blur = new Mat();
            Cv2.GaussianBlur(srcGray, blur, new Size(3, 3), 0);

            var bin = new Mat();
            Cv2.Threshold(blur, bin, 0, 255, ThresholdTypes.BinaryInv | ThresholdTypes.Otsu);

            Cv2.FindContours(bin.Clone(), out Point[][] contours, out _, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
            if (contours == null || contours.Length == 0)
                return new Mat(new Size(canvas, canvas), MatType.CV_8UC1, Scalar.Black);

            var rect = Cv2.BoundingRect(contours[0]);
            for (int i = 1; i < contours.Length; i++)
                rect = UnionRect(rect, Cv2.BoundingRect(contours[i]));

            int pad = 6;
            rect.X = Math.Max(0, rect.X - pad);
            rect.Y = Math.Max(0, rect.Y - pad);
            rect.Width = Math.Min(bin.Width - rect.X, rect.Width + 2 * pad);
            rect.Height = Math.Min(bin.Height - rect.Y, rect.Height + 2 * pad);

            using var roi = new Mat(bin, rect);

            int targetMax = (int)(canvas * fitRatio);
            double scale = (double)targetMax / Math.Max(roi.Width, roi.Height);
            if (scale <= 0) scale = 1.0;

            using var resized = new Mat();
            Cv2.Resize(roi, resized, new Size(), scale, scale, InterpolationFlags.Area);

            var canvasMat = new Mat(new Size(canvas, canvas), MatType.CV_8UC1, Scalar.Black);
            int x = (canvas - resized.Width) / 2;
            int y = (canvas - resized.Height) / 2;
            using var roiCanvas = new Mat(canvasMat, new Rect(x, y, resized.Width, resized.Height));
            resized.CopyTo(roiCanvas);

            return canvasMat;
        }

        private static Rect UnionRect(Rect a, Rect b)
        {
            int x1 = Math.Min(a.X, b.X);
            int y1 = Math.Min(a.Y, b.Y);
            int x2 = Math.Max(a.X + a.Width, b.X + b.Width);
            int y2 = Math.Max(a.Y + a.Height, b.Y + b.Height);
            return new Rect(x1, y1, Math.Max(1, x2 - x1), Math.Max(1, y2 - y1));
        }

        private static MotionTypes ToMotionType(AlignMode m) => m switch
        {
            AlignMode.Euclidean => MotionTypes.Euclidean,
            AlignMode.Homography => MotionTypes.Homography,
            _ => MotionTypes.Affine
        };

        // ECC alignment (giảm lệch dịch/chỉnh quay)
        private static Mat AlignTo(Mat reference, Mat moving, MotionTypes mode)
        {
            using var refMask = new Mat(); Cv2.Threshold(reference, refMask, 0, 255, ThresholdTypes.Binary);

            using var refF = new Mat(); reference.ConvertTo(refF, MatType.CV_32F, 1.0 / 255.0);
            using var movF = new Mat(); moving.ConvertTo(movF, MatType.CV_32F, 1.0 / 255.0);

            Cv2.GaussianBlur(refF, refF, new Size(5, 5), 0);
            Cv2.GaussianBlur(movF, movF, new Size(5, 5), 0);

            Mat warp = (mode == MotionTypes.Homography) ? Mat.Eye(3, 3, MatType.CV_32F)
                                                        : Mat.Eye(2, 3, MatType.CV_32F);
            var criteria = new TermCriteria(CriteriaTypes.Count | CriteriaTypes.Eps, 200, 1e-6);

            try
            {
                Cv2.FindTransformECC(refF, movF, warp, mode, criteria, refMask, 5);

                var warped = new Mat(reference.Size(), MatType.CV_8UC1);
                if (mode == MotionTypes.Homography)
                    Cv2.WarpPerspective(moving, warped, warp, reference.Size(), InterpolationFlags.Linear, BorderTypes.Constant, Scalar.Black);
                else
                    Cv2.WarpAffine(moving, warped, warp, reference.Size(), InterpolationFlags.Linear, BorderTypes.Constant, Scalar.Black);

                warp.Dispose();
                return warped;
            }
            catch
            {
                warp.Dispose();
                return moving.Clone();
            }
        }

        // ===== Metrics phụ =====

        private static double ComputeSSIM(Mat img1, Mat img2)
        {
            using var I1 = new Mat(); img1.ConvertTo(I1, MatType.CV_32F, 1.0 / 255.0);
            using var I2 = new Mat(); img2.ConvertTo(I2, MatType.CV_32F, 1.0 / 255.0);

            using var mu1 = new Mat(); using var mu2 = new Mat();
            Cv2.GaussianBlur(I1, mu1, new Size(11, 11), 1.5);
            Cv2.GaussianBlur(I2, mu2, new Size(11, 11), 1.5);

            using var mu1_2 = mu1.Mul(mu1);
            using var mu2_2 = mu2.Mul(mu2);
            using var mu1_mu2 = mu1.Mul(mu2);

            using var tmp = new Mat();

            using var sigma1_2 = new Mat();
            Cv2.GaussianBlur(I1.Mul(I1), tmp, new Size(11, 11), 1.5);
            Cv2.Subtract(tmp, mu1_2, sigma1_2);

            using var sigma2_2 = new Mat();
            Cv2.GaussianBlur(I2.Mul(I2), tmp, new Size(11, 11), 1.5);
            Cv2.Subtract(tmp, mu2_2, sigma2_2);

            using var sigma12 = new Mat();
            Cv2.GaussianBlur(I1.Mul(I2), tmp, new Size(11, 11), 1.5);
            Cv2.Subtract(tmp, mu1_mu2, sigma12);

            const double C1 = 0.01 * 0.01;
            const double C2 = 0.03 * 0.03;

            using var t1 = new Mat(); Cv2.Add(mu1_mu2 * 2, new Scalar(C1), t1);
            using var t2 = new Mat(); Cv2.Add(sigma12 * 2, new Scalar(C2), t2);
            using var t3 = new Mat(); Cv2.Add(mu1_2, mu2_2, t3); Cv2.Add(t3, new Scalar(C1), t3);
            using var t4 = new Mat(); Cv2.Add(sigma1_2, sigma2_2, t4); Cv2.Add(t4, new Scalar(C2), t4);

            using var numerator = new Mat(); Cv2.Multiply(t1, t2, numerator);
            using var denominator = new Mat(); Cv2.Multiply(t3, t4, denominator);
            using var denomSafe = new Mat(); Cv2.Add(denominator, new Scalar(1e-12), denomSafe);

            using var ssimMap = new Mat(); Cv2.Divide(numerator, denomSafe, ssimMap);
            return Cv2.Mean(ssimMap).Val0;
        }

        private static (double dice, double iou) ComputeDiceIoU(Mat A, Mat B)
        {
            using var A_ = new Mat(); using var B_ = new Mat();
            Cv2.Threshold(A, A_, 0, 255, ThresholdTypes.Binary);
            Cv2.Threshold(B, B_, 0, 255, ThresholdTypes.Binary);

            using var inter = new Mat(); Cv2.BitwiseAnd(A_, B_, inter);

            int a = Cv2.CountNonZero(A_);
            int b = Cv2.CountNonZero(B_);
            int intersection = Cv2.CountNonZero(inter);
            int union_ = a + b - intersection;

            double dice = (a + b) == 0 ? 1.0 : (2.0 * intersection) / (a + b);
            double iou = (union_ == 0) ? 1.0 : (double)intersection / union_;
            return (dice, iou);
        }

        private static double ComputeTolerantDice(Mat A, Mat B, int radius)
        {
            using var A_ = new Mat(); using var B_ = new Mat();
            Cv2.Threshold(A, A_, 0, 255, ThresholdTypes.Binary);
            Cv2.Threshold(B, B_, 0, 255, ThresholdTypes.Binary);

            using var kernel = Cv2.GetStructuringElement(MorphShapes.Ellipse, new Size(2 * radius + 1, 2 * radius + 1));
            using var Ad = new Mat(); Cv2.Dilate(A_, Ad, kernel);
            using var Bd = new Mat(); Cv2.Dilate(B_, Bd, kernel);

            using var inter = new Mat(); Cv2.BitwiseAnd(Ad, Bd, inter);

            int a = Math.Max(1, Cv2.CountNonZero(Ad));
            int b = Math.Max(1, Cv2.CountNonZero(Bd));
            int i = Cv2.CountNonZero(inter);

            return (2.0 * i) / (a + b);
        }

        private static double ComputeShapeDice(Mat A, Mat B, int radius)
        {
            using var A_ = new Mat(); using var B_ = new Mat();
            Cv2.Threshold(A, A_, 0, 255, ThresholdTypes.Binary);
            Cv2.Threshold(B, B_, 0, 255, ThresholdTypes.Binary);

            using var k3 = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(3, 3));

            using var A_edge = new Mat();
            Cv2.MorphologyEx(A_, A_edge, MorphTypes.Gradient, k3);
            Cv2.Threshold(A_edge, A_edge, 0, 255, ThresholdTypes.Binary);

            using var B_edge = new Mat();
            Cv2.MorphologyEx(B_, B_edge, MorphTypes.Gradient, k3);
            Cv2.Threshold(B_edge, B_edge, 0, 255, ThresholdTypes.Binary);

            using var kr = Cv2.GetStructuringElement(MorphShapes.Ellipse, new Size(2 * radius + 1, 2 * radius + 1));
            using var Ad = new Mat(); Cv2.Dilate(A_edge, Ad, kr);
            using var Bd = new Mat(); Cv2.Dilate(B_edge, Bd, kr);

            using var inter = new Mat(); Cv2.BitwiseAnd(Ad, Bd, inter);

            int a = Math.Max(1, Cv2.CountNonZero(Ad));
            int b = Math.Max(1, Cv2.CountNonZero(Bd));
            int i = Cv2.CountNonZero(inter);

            return (2.0 * i) / (a + b);
        }

        private static double ComputeSymmetricChamfer(Mat A, Mat B)
        {
            double dAB = AvgDistToOtherMask(A, B);
            double dBA = AvgDistToOtherMask(B, A);
            return (dAB + dBA) / 2.0;
        }

        private static double AvgDistToOtherMask(Mat srcMask, Mat tgtMask)
        {
            using var tgtBg = new Mat(); Cv2.BitwiseNot(tgtMask, tgtBg);
            using var dist = new Mat(); Cv2.DistanceTransform(tgtBg, dist, DistanceTypes.L2, DistanceTransformMasks.Mask3);

            double sum = 0.0; long cnt = 0;
            for (int y = 0; y < srcMask.Rows; y++)
                for (int x = 0; x < srcMask.Cols; x++)
                    if (srcMask.At<byte>(y, x) > 0) { sum += dist.At<float>(y, x); cnt++; }

            return cnt == 0 ? 0.0 : sum / cnt;
        }

        private static double ComputeMatchShapes(Mat A, Mat B)
        {
            var c1 = FindExternalContours(A);
            var c2 = FindExternalContours(B);
            if (c1.Length == 0 || c2.Length == 0) return 999.0;

            var cont1 = LargestContour(c1);
            var cont2 = LargestContour(c2);
            return Cv2.MatchShapes(cont1, cont2, ShapeMatchModes.I1, 0);
        }

        private static Point[][] FindExternalContours(Mat bin)
        {
            Cv2.FindContours(bin.Clone(), out Point[][] contours, out _, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
            return contours;
        }

        private static Point[] LargestContour(Point[][] cs)
        {
            int idx = 0; double maxA = 0;
            for (int i = 0; i < cs.Length; i++)
            {
                double area = Cv2.ContourArea(cs[i]);
                if (area > maxA) { maxA = area; idx = i; }
            }
            return cs[idx];
        }

        private static Mat BuildOverlay(Mat A, Mat B)
        {
            using var A_ = new Mat(); using var B_ = new Mat();
            Cv2.Threshold(A, A_, 0, 255, ThresholdTypes.Binary);
            Cv2.Threshold(B, B_, 0, 255, ThresholdTypes.Binary);

            using var overlap = new Mat(); Cv2.BitwiseAnd(A_, B_, overlap);
            using var Aonly = new Mat(); Cv2.Subtract(A_, overlap, Aonly);
            using var Bonly = new Mat(); Cv2.Subtract(B_, overlap, Bonly);

            var overlay = new Mat(A.Size(), MatType.CV_8UC3, Scalar.Black);
            overlay.SetTo(new Scalar(255, 255, 255), overlap); // trùng: trắng
            overlay.SetTo(new Scalar(0, 0, 255), Aonly);       // A-only: đỏ
            overlay.SetTo(new Scalar(0, 255, 0), Bonly);       // B-only: xanh
            return overlay;
        }

        private static (double coverA, double coverB, double scoreMin, double scoreMax)
            ComputeTolerantOverlapStrict(Mat A, Mat B, int radius)
        {
            using var A_ = new Mat(); using var B_ = new Mat();
            Cv2.Threshold(A, A_, 0, 255, ThresholdTypes.Binary);
            Cv2.Threshold(B, B_, 0, 255, ThresholdTypes.Binary);

            using var kernel = Cv2.GetStructuringElement(MorphShapes.Ellipse, new Size(2 * radius + 1, 2 * radius + 1));

            using var B_dil = new Mat(); Cv2.Dilate(B_, B_dil, kernel);
            using var A_match = new Mat(); Cv2.BitwiseAnd(A_, B_dil, A_match);
            int matchedA = Cv2.CountNonZero(A_match);

            using var A_dil = new Mat(); Cv2.Dilate(A_, A_dil, kernel);
            using var B_match = new Mat(); Cv2.BitwiseAnd(B_, A_dil, B_match);
            int matchedB = Cv2.CountNonZero(B_match);

            int a = Math.Max(1, Cv2.CountNonZero(A_));
            int b = Math.Max(1, Cv2.CountNonZero(B_));

            double coverA = (double)matchedA / a;
            double coverB = (double)matchedB / b;
            double scoreMin = Math.Min(coverA, coverB);
            double scoreMax = Math.Max(coverA, coverB);

            return (coverA, coverB, scoreMin, scoreMax);
        }

        private static int EstimateToleranceRadiusAuto(Mat A, Mat B)
        {
            using var A_ = new Mat(); Cv2.Threshold(A, A_, 0, 255, ThresholdTypes.Binary);
            using var B_ = new Mat(); Cv2.Threshold(B, B_, 0, 255, ThresholdTypes.Binary);

            using var dA = new Mat(); Cv2.DistanceTransform(A_, dA, DistanceTypes.L2, DistanceTransformMasks.Mask3);
            using var dB = new Mat(); Cv2.DistanceTransform(B_, dB, DistanceTypes.L2, DistanceTransformMasks.Mask3);

            double halfA = Cv2.Mean(dA, A_).Val0;
            double halfB = Cv2.Mean(dB, B_).Val0;
            double half = (halfA + halfB) / 2.0;

            int r = (int)Math.Round(Clamp(0.8 * half, 3.0, 10.0));
            return r;
        }

        private static double Clamp(double v, double min, double max)
            => v < min ? min : (v > max ? max : v);
    }
}
