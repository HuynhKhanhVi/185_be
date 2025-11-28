using AIDI.Core.Services.Settings;
using AIDI.Dapper;
using AIDI.Define;
using AIDI.Model.Databases.Settings;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Features2D;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Emgu.CV.XObjdetect;
using Microsoft.AspNetCore.Components.Forms;
using OfficeOpenXml;
using Renci.SshNet.Security;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Unity;

namespace AIDI.Core.Utils
{
    public enum SignType
    {
        Signature = 0, // Transparent background (keep alpha) after encryption
        Stamp = 1      // Transparent background (keep alpha)
    }

    public class SignEncryptUtil
    {
        // ============================== Basic config ==============================
        private static int defaultFontSize = 1;   // Default base cell size fallback
        private static bool invert = false;
        private static bool useRandomChars = false;
        private static string charSet = "01";
        private static readonly byte[] key = Encoding.UTF8.GetBytes("12345678901234567890123456789012");
        private static readonly byte[] iv = Encoding.UTF8.GetBytes("1234567890123456"); // 16 bytes

        // Service for dynamic fontSize loading
        private static ISettingNotificationService _settingService;

        // ============================== Per-type background/flatten ==============================
        // Signature: NOW transparent + DO NOT flatten (to preserve alpha)
        public static Color SignatureBackgroundColor = Color.Transparent;
        public static bool FlattenSignatureTo24bpp = false;

        // Stamp: transparent + DO NOT flatten (keep alpha)
        public static Color StampBackgroundColor = Color.Transparent;
        public static bool FlattenStampTo24bpp = false;

        // ============================== Stamp config ==============================
        public static bool EnableAdvancedStampProcessing = true;
        public static int StampHighResScale = 3;
        public static float StampBrightnessBoost = 1.18f;
        public static float StampGlowIntensity = 0.085f;
        public static int StampGlowAlpha = 100;
        public static float StampPadding = 0.05f;
        public static string StampFontFamily = "Arial Rounded MT Bold";

        // ============================== Signature config ==============================
        public static bool EnableAdvancedSignatureProcessing = true;
        public static int SignatureHighResScale = 4;
        public static float SignaturePadding = 0.02f;
        public static string SignatureFontFamily = "Arial Black";
        public static float SignatureBoldness = 1.5f;

        // ============================== Mini-bit config ==============================
        public static bool EnableMiniBit = true;     // one cell smaller
        public static float MiniBitScale = 0.75f;    // 0.40–0.95
        public static int MiniBitSeed = 20250909; // -1 => random each run

        // ============================== Signature weight config (NEW) ==============================
        public static int SignatureFillAlpha = 255;  // fill opacity (0-255)
        public static int SignatureStrokeAlpha = 190;  // stroke opacity (0-255)
        public static float SignatureStrokeWidth = 1.4f; // base stroke px (scaled in high-res)
        public static bool SignatureUsePath = true; // draw with GraphicsPath (fill+stroke)

        // ============================================================================

        /// <summary>
        /// Initialize the setting service for dynamic fontSize loading
        /// </summary>
        public static void Initialize(ISettingNotificationService settingService)
        {
            _settingService = settingService;
        }

        /// <summary>
        /// Get fontSize dynamically from database or return default value
        /// </summary>
        private static int GetFontSize()
        {
            try
            {
                if (string.IsNullOrEmpty(ConnectionConstants.CORE_CONNECTION2_STRING))
                {
                    Console.WriteLine("Connection string is null or empty, using default fontSize");
                    return defaultFontSize;
                }

                using (var context = new Core2Context())
                {
                    var setting = context.Query<SettingsNotification>(
                        "SELECT * FROM SettingsNotification WHERE [Key] = @Key AND IsActive = 1",
                        new { Key = "SignEncrypt_FontSize" }).FirstOrDefault();

                    if (setting != null && int.TryParse(setting.Value, out int fontSize))
                    {
                        Console.WriteLine($"Retrieved fontSize from database: {fontSize}");
                        return Math.Max(1, Math.Min(50, fontSize));
                    }
                    else
                    {
                        Console.WriteLine("Setting not found or invalid value, using default fontSize");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading fontSize from database: {ex.Message}");
            }
            return defaultFontSize;
        }

        /// <summary>
        /// Update fontSize in database
        /// </summary>
        public static bool UpdateFontSize(int newFontSize)
        {
            try
            {
                if (_settingService == null)
                    return false;

                if (newFontSize < 1 || newFontSize > 50)
                    return false;

                var existingSetting = _settingService.GetSettingNotiByKey("SignEncrypt_FontSize");
                if (existingSetting != null)
                {
                    return _settingService.UpdateValue("SignEncrypt_FontSize", newFontSize.ToString());
                }
                else
                {
                    // Not creating new setting here
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public static string ImageToBase64(Bitmap bitmap)
        {
            using var memoryStream = new MemoryStream();
            bitmap.Save(memoryStream, ImageFormat.Png);
            return Convert.ToBase64String(memoryStream.ToArray());
        }

        public static string EncryptBase64(string base64)
        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            using var enc = aes.CreateEncryptor(aes.Key, aes.IV);
            byte[] bytes = Encoding.UTF8.GetBytes(base64);
            byte[] cipherBytes = enc.TransformFinalBlock(bytes, 0, bytes.Length);
            return Convert.ToBase64String(cipherBytes);
        }

        public static string DecryptBase64(string cipherBase64)
        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            using var dec = aes.CreateDecryptor(aes.Key, aes.IV);
            byte[] cipherBytes = Convert.FromBase64String(cipherBase64);
            byte[] plainBytes = dec.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
            return Encoding.UTF8.GetString(plainBytes);
        }

        public static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        public static byte[,] ToGrayscale(Bitmap bitmap)
        {
            int width = bitmap.Width, height = bitmap.Height;
            var result = new byte[height, width];

            var rect = new Rectangle(0, 0, width, height);
            var data = bitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

            try
            {
                IntPtr ptr = data.Scan0;
                int stride = data.Stride;

                for (int y = 0; y < height; y++)
                {
                    IntPtr row = ptr + y * stride;
                    for (int x = 0; x < width; x++)
                    {
                        byte b = Marshal.ReadByte(row, x * 4 + 0);
                        byte g = Marshal.ReadByte(row, x * 4 + 1);
                        byte r = Marshal.ReadByte(row, x * 4 + 2);

                        int lum = (int)(0.299 * r + 0.587 * g + 0.114 * b);
                        if (lum < 0) lum = 0;
                        if (lum > 255) lum = 255;

                        result[y, x] = (byte)lum;
                    }
                }
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
            return result;
        }

        public static int OtsuThreshold(byte[,] gray)
        {
            int h = gray.GetLength(0), w = gray.GetLength(1);
            var hist = new long[256];
            long total = (long)w * h;

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    hist[gray[y, x]]++;

            long sum = 0;
            for (int t = 0; t < 256; t++) sum += t * hist[t];

            long sumB = 0, wB = 0;
            double varMax = -1;
            int threshold = 128;

            for (int t = 0; t < 256; t++)
            {
                wB += hist[t];
                if (wB == 0) continue;
                long wF = total - wB;
                if (wF == 0) break;

                sumB += t * hist[t];
                double mB = sumB / (double)wB;
                double mF = (sum - sumB) / (double)wF;

                double val = wB * wF * (mB - mF) * (mB - mF);
                if (val > varMax)
                {
                    varMax = val;
                    threshold = t;
                }
            }
            return threshold;
        }

        // ============================================================================

        private static Color BoostBrightRed(Color c)
        {
            int r = Math.Min(255, (int)(c.R * 1.2));
            int g = (int)(c.G * 0.6);
            int b = (int)(c.B * 0.6);
            return Color.FromArgb(255, r, g, b);
        }

        private static Color Lighten(Color c, float factor = 1.2f)
        {
            int r = Math.Min(255, (int)(c.R * factor));
            int g = Math.Min(255, (int)(c.G * factor));
            int b = Math.Min(255, (int)(c.B * factor));
            return Color.FromArgb(255, r, g, b);
        }

        private static Color TintTowardsWhite(Color c, float t)
        {
            if (t < 0f) t = 0f; if (t > 1f) t = 1f;
            int r = (int)(c.R + (255 - c.R) * t);
            int g = (int)(c.G + (255 - c.G) * t);
            int b = (int)(c.B + (255 - c.B) * t);
            return Color.FromArgb(255, r, g, b);
        }

        private static Color StrongestInkColor(Bitmap bmp, int x0, int y0, int bw, int bh, int thr, bool invert)
        {
            int h = bmp.Height, w = bmp.Width;
            int x1 = Math.Min(x0 + bw, w);
            int y1 = Math.Min(y0 + bh, h);

            if (x0 >= w || y0 >= h) return Color.Transparent;

            int maxAlpha = 0;
            Color strongest = Color.Transparent;

            for (int y = y0; y < y1; y++)
            {
                for (int x = x0; x < x1; x++)
                {
                    Color px = bmp.GetPixel(x, y);
                    if (px.A == 0) continue;

                    int lum = (int)(0.299 * px.R + 0.587 * px.G + 0.114 * px.B);
                    bool isInk = lum <= thr;
                    if (invert) isInk = !isInk;
                    if (!isInk) continue;

                    if (px.A > maxAlpha)
                    {
                        strongest = px;
                        maxAlpha = px.A;
                    }
                }
            }

            if (maxAlpha == 0) return Color.Transparent;
            return Color.FromArgb(255, strongest.R, strongest.G, strongest.B);
        }

        private static float InkCoverage(byte[,] gray, int x0, int y0, int bw, int bh, int thr, bool invert)
        {
            int h = gray.GetLength(0), w = gray.GetLength(1);
            int x1 = Math.Min(x0 + bw, w);
            int y1 = Math.Min(y0 + bh, h);

            if (x0 >= w || y0 >= h) return 0f;

            int total = (x1 - x0) * (y1 - y0);
            if (total <= 0) return 0f;

            int ink = 0;
            for (int y = y0; y < y1; y++)
            {
                for (int x = x0; x < x1; x++)
                {
                    bool isInk = gray[y, x] <= thr;
                    if (invert) isInk = !isInk;
                    if (isInk) ink++;
                }
            }
            return ink / (float)total;
        }

        private static Font CreateStampFont(float size, FontStyle style)
        {
            try
            {
                return new Font(StampFontFamily, size, style, GraphicsUnit.Pixel);
            }
            catch
            {
                return new Font(FontFamily.GenericSansSerif, size, style, GraphicsUnit.Pixel);
            }
        }

        private static Font CreateSignatureFont(float size, FontStyle style)
        {
            try
            {
                return new Font(SignatureFontFamily, size, FontStyle.Bold, GraphicsUnit.Pixel);
            }
            catch
            {
                return new Font(FontFamily.GenericMonospace, size, FontStyle.Bold, GraphicsUnit.Pixel);
            }
        }

        // ============================================================================

        private static Bitmap ProcessAdvancedSignature(Bitmap originalBitmap, byte[,] gray, int threshold, int width, int height, Color backgroundColor)
        {
            int fontSize = GetFontSize(); // Get dynamic fontSize
            int scale = Math.Max(1, SignatureHighResScale);
            int bigW = width * scale, bigH = height * scale;

            using var big = new Bitmap(bigW, bigH, PixelFormat.Format32bppArgb);
            using var gb = Graphics.FromImage(big);

            // Transparent background for signature
            gb.Clear(backgroundColor);
            gb.SmoothingMode = SmoothingMode.HighQuality;
            gb.PixelOffsetMode = PixelOffsetMode.HighQuality;
            gb.CompositingQuality = CompositingQuality.HighQuality;
            // IMPORTANT: ClearType causes light fringes on alpha. Use AntiAliasGridFit for transparent.
            gb.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            int stepX = fontSize * scale;
            int stepY = fontSize * scale;

            float miniScale = Math.Max(0.4f, Math.Min(0.95f, MiniBitScale));

            using var fontNormal = CreateSignatureFont(fontSize * scale, FontStyle.Bold);
            using var fontMini = CreateSignatureFont(Math.Max(1f, fontSize * scale * miniScale), FontStyle.Bold);

            using var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            var rnd = new Random(1337);
            int seq = 0;

            // collect drawable cells
            var cells = new List<Point>();
            for (int y = 0; y < bigH; y += stepY)
            {
                for (int x = 0; x < bigW; x += stepX)
                {
                    int gx = x / scale;
                    int gy = y / scale;

                    float coverage = InkCoverage(gray, gx, gy, fontSize, fontSize, threshold, invert);
                    if (coverage > 0f) cells.Add(new Point(x, y));
                }
            }

            // pick mini cell
            Point? miniCell = null;
            if (EnableMiniBit && cells.Count > 0)
            {
                var picker = (MiniBitSeed == -1) ? new Random() : new Random(MiniBitSeed);
                miniCell = cells[picker.Next(cells.Count)];
            }

            // draw
            for (int y = 0; y < bigH; y += stepY)
            {
                for (int x = 0; x < bigW; x += stepX)
                {
                    int gx = x / scale;
                    int gy = y / scale;

                    float coverage = InkCoverage(gray, gx, gy, fontSize, fontSize, threshold, invert);
                    if (coverage <= 0f) continue;

                    Color col = Color.Black; // pure black signature

                    char ch = useRandomChars
                        ? charSet[rnd.Next(charSet.Length)]
                        : charSet[seq++ % charSet.Length];

                    var rect = new RectangleF(
                        x + SignaturePadding * stepX,
                        y + SignaturePadding * stepY,
                        stepX * (1 - 2 * SignaturePadding),
                        stepY * (1 - 2 * SignaturePadding));

                    bool isMini = miniCell.HasValue && miniCell.Value.X == x && miniCell.Value.Y == y;
                    var fontToUse = isMini ? fontMini : fontNormal;

                    // ======= DRAW WITH GRAPHICSPATH: FILL + STROKE (bold & crisp) =======
                    if (SignatureUsePath)
                    {
                        using var fillBrush = new SolidBrush(Color.FromArgb(SignatureFillAlpha, col.R, col.G, col.B));
                        using var path = new GraphicsPath();
                        float emSize = fontToUse.Size; // Pixel unit from CreateSignatureFont

                        path.AddString(
                            ch.ToString(),
                            fontToUse.FontFamily,
                            (int)fontToUse.Style,
                            emSize,
                            rect,
                            fmt
                        );

                        gb.FillPath(fillBrush, path);

                        using var pen = new Pen(Color.FromArgb(SignatureStrokeAlpha, col.R, col.G, col.B), Math.Max(0.5f, SignatureStrokeWidth * scale));
                        pen.LineJoin = LineJoin.Round;
                        gb.DrawPath(pen, path);
                    }
                    else
                    {
                        using var brush = new SolidBrush(Color.FromArgb(255, col.R, col.G, col.B));
                        gb.DrawString(ch.ToString(), fontToUse, brush, rect, fmt);

                        // Slight multipass boldness (fallback)
                        for (float offsetX = -0.5f; offsetX <= 0.5f; offsetX += 0.5f)
                        {
                            for (float offsetY = -0.5f; offsetY <= 0.5f; offsetY += 0.5f)
                            {
                                if (offsetX == 0 && offsetY == 0) continue;

                                var boldRect = new RectangleF(rect.X + offsetX, rect.Y + offsetY, rect.Width, rect.Height);
                                using var boldBrush = new SolidBrush(Color.FromArgb(60, col.R, col.G, col.B));
                                gb.DrawString(ch.ToString(), fontToUse, boldBrush, boldRect, fmt);
                            }
                        }
                    }
                }
            }

            // Downscale back
            var outBmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using var go = Graphics.FromImage(outBmp);
            go.Clear(backgroundColor); // keep transparent
            go.InterpolationMode = InterpolationMode.HighQualityBicubic;
            go.SmoothingMode = SmoothingMode.AntiAlias;
            go.PixelOffsetMode = PixelOffsetMode.HighQuality;
            go.DrawImage(big, new Rectangle(0, 0, width, height));

            return outBmp;
        }

        private static Bitmap ProcessAdvancedStamp(Bitmap originalBitmap, byte[,] gray, int threshold, int width, int height, Color backgroundColor)
        {
            int fontSize = GetFontSize(); // Get dynamic fontSize
            int scale = Math.Max(1, StampHighResScale);
            int bigW = width * scale, bigH = height * scale;

            using var big = new Bitmap(bigW, bigH, PixelFormat.Format32bppArgb);
            using var gb = Graphics.FromImage(big);

            gb.Clear(backgroundColor); // transparent for stamp
            gb.SmoothingMode = SmoothingMode.HighQuality;
            gb.PixelOffsetMode = PixelOffsetMode.HighQuality;
            gb.CompositingQuality = CompositingQuality.HighQuality;
            gb.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            int stepX = fontSize * scale;
            int stepY = fontSize * scale;

            float miniScale = Math.Max(0.4f, Math.Min(0.95f, MiniBitScale));

            using var fontNormal = CreateStampFont(fontSize * scale, FontStyle.Regular);
            using var fontMini = CreateStampFont(Math.Max(1f, fontSize * scale * miniScale), FontStyle.Regular);

            using var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            var rnd = new Random(1337);
            int seq = 0;

            // collect drawable cells
            var cells = new List<Point>();
            for (int y = 0; y < bigH; y += stepY)
            {
                for (int x = 0; x < bigW; x += stepX)
                {
                    int gx = x / scale;
                    int gy = y / scale;
                    float coverage = InkCoverage(gray, gx, gy, fontSize, fontSize, threshold, invert);
                    if (coverage > 0f) cells.Add(new Point(x, y));
                }
            }

            // pick mini cell
            Point? miniCell = null;
            if (EnableMiniBit && cells.Count > 0)
            {
                var picker = (MiniBitSeed == -1) ? new Random() : new Random(MiniBitSeed);
                miniCell = cells[picker.Next(cells.Count)];
            }

            // draw
            for (int y = 0; y < bigH; y += stepY)
            {
                for (int x = 0; x < bigW; x += stepX)
                {
                    int gx = x / scale;
                    int gy = y / scale;

                    float coverage = InkCoverage(gray, gx, gy, fontSize, fontSize, threshold, invert);
                    if (coverage <= 0f) continue;

                    Color col = StrongestInkColor(originalBitmap, gx, gy, fontSize, fontSize, threshold, invert);
                    if (col.A == 0) continue;
                    col = BoostBrightRed(col);
                    col = Lighten(col, StampBrightnessBoost);

                    char ch = useRandomChars
                        ? charSet[rnd.Next(charSet.Length)]
                        : charSet[seq++ % charSet.Length];

                    var rect = new RectangleF(
                        x + StampPadding * stepX,
                        y + StampPadding * stepY,
                        stepX * (1 - 2 * StampPadding),
                        stepY * (1 - 2 * StampPadding));

                    bool isMini = miniCell.HasValue && miniCell.Value.X == x && miniCell.Value.Y == y;
                    var fontToUse = isMini ? fontMini : fontNormal;

                    // Glow (alpha-friendly)
                    Color glowCol = TintTowardsWhite(col, StampGlowIntensity);
                    int glowRadius = Math.Max(2, (int)Math.Ceiling((scale + 1) * (isMini ? miniScale : 1f)));

                    RectangleF glowBounds = new RectangleF(
                        rect.X - glowRadius,
                        rect.Y - glowRadius,
                        rect.Width + 2 * glowRadius,
                        rect.Height + 2 * glowRadius
                    );

                    using (var gp = new GraphicsPath())
                    {
                        gp.AddEllipse(glowBounds);
                        using var pgb = new PathGradientBrush(gp)
                        {
                            CenterColor = Color.FromArgb(StampGlowAlpha, glowCol.R, glowCol.G, glowCol.B),
                            SurroundColors = new[] { Color.FromArgb(0, glowCol.R, glowCol.G, glowCol.B) }
                        };
                        gb.FillPath(pgb, gp);
                    }

                    using var brush = new SolidBrush(Color.FromArgb(255, col.R, col.G, col.B));
                    gb.DrawString(ch.ToString(), fontToUse, brush, rect, fmt);
                }
            }

            // Downscale back
            var outBmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using var go = Graphics.FromImage(outBmp);
            go.Clear(backgroundColor); // transparent
            go.InterpolationMode = InterpolationMode.HighQualityBicubic;
            go.SmoothingMode = SmoothingMode.AntiAlias;
            go.PixelOffsetMode = PixelOffsetMode.HighQuality;
            go.DrawImage(big, new Rectangle(0, 0, width, height));

            return outBmp;
        }

        private static Bitmap ProcessTraditional(Bitmap bitmap, byte[,] gray, int threshold, int width, int height, SignType signType, Color backgroundColor)
        {
            int fontSize = GetFontSize(); // Get dynamic fontSize
            var outBitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using var graphics = Graphics.FromImage(outBitmap);

            graphics.Clear(backgroundColor); // transparent for both types now
            // IMPORTANT: avoid ClearType on transparent
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            FontStyle fontStyle = signType == SignType.Signature ? FontStyle.Bold : FontStyle.Regular;

            float miniScale = Math.Max(0.4f, Math.Min(0.95f, MiniBitScale));
            using var fontNormal = new Font(FontFamily.GenericMonospace, fontSize, fontStyle, GraphicsUnit.Pixel);
            using var fontMini = new Font(FontFamily.GenericMonospace, Math.Max(1f, fontSize * miniScale), fontStyle, GraphicsUnit.Pixel);

            Color brushColor = signType == SignType.Signature ? Color.Black : Color.FromArgb(255, 220, 20, 60);
            using var solidBrush = new SolidBrush(brushColor);

            int stepX = fontSize;
            int stepY = fontSize;

            // collect drawable cells
            var cells = new List<Point>();
            for (int y = 0; y < height; y += stepY)
            {
                for (int x = 0; x < width; x += stepX)
                {
                    bool hasInk = false;
                    for (int yy = 0; yy < stepY && y + yy < height && !hasInk; yy++)
                    {
                        for (int xx = 0; xx < stepX && x + xx < width; xx++)
                        {
                            bool isInk = gray[y + yy, x + xx] <= threshold;
                            if (invert) isInk = !isInk;
                            if (isInk) { hasInk = true; break; }
                        }
                    }
                    if (hasInk) cells.Add(new Point(x, y));
                }
            }

            Point? miniCell = null;
            if (EnableMiniBit && cells.Count > 0)
            {
                var picker = (MiniBitSeed == -1) ? new Random() : new Random(MiniBitSeed);
                miniCell = cells[picker.Next(cells.Count)];
            }

            var random = new Random();
            int seq = 0;

            for (int y = 0; y < height; y += stepY)
            {
                for (int x = 0; x < width; x += stepX)
                {
                    bool hasInk = false;
                    for (int yy = 0; yy < stepY && y + yy < height && !hasInk; yy++)
                    {
                        for (int xx = 0; xx < stepX && x + xx < width; xx++)
                        {
                            bool isInk = gray[y + yy, x + xx] <= threshold;
                            if (invert) isInk = !isInk;
                            if (isInk) { hasInk = true; break; }
                        }
                    }
                    if (!hasInk) continue;

                    char ch = useRandomChars ? charSet[random.Next(charSet.Length)] : charSet[seq++ % charSet.Length];

                    RectangleF rectangleF = new RectangleF(x, y, stepX, stepY);
                    bool isMini = miniCell.HasValue && miniCell.Value.X == x && miniCell.Value.Y == y;
                    var fontToUse = isMini ? fontMini : fontNormal;

                    if (signType == SignType.Stamp)
                    {
                        // Slight shadow still OK on transparent background
                        for (int off = 0; off <= 1; off++)
                        {
                            var offsetRect = new RectangleF(x + off, y + off, stepX, stepY);
                            graphics.DrawString(ch.ToString(), fontToUse, solidBrush, offsetRect,
                                new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                        }
                    }
                    else
                    {
                        // ======= Signature: draw with GraphicsPath for bold crisp strokes =======
                        if (SignatureUsePath)
                        {
                            using var fillBrush = new SolidBrush(Color.FromArgb(SignatureFillAlpha, brushColor.R, brushColor.G, brushColor.B));
                            using var path = new GraphicsPath();
                            float emSize = fontToUse.Size;

                            path.AddString(
                                ch.ToString(),
                                fontToUse.FontFamily,
                                (int)fontToUse.Style,
                                emSize,
                                rectangleF,
                                new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }
                            );

                            graphics.FillPath(fillBrush, path);
                            using var pen = new Pen(Color.FromArgb(SignatureStrokeAlpha, brushColor.R, brushColor.G, brushColor.B), Math.Max(0.5f, SignatureStrokeWidth));
                            pen.LineJoin = LineJoin.Round;
                            graphics.DrawPath(pen, path);
                        }
                        else
                        {
                            graphics.DrawString(ch.ToString(), fontToUse, solidBrush, rectangleF,
                                new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });

                            // reduced halo on transparent backgrounds
                            var boldRect1 = new RectangleF(x + 0.3f, y, stepX, stepY);
                            var boldRect2 = new RectangleF(x, y + 0.3f, stepX, stepY);
                            using var halfBrush = new SolidBrush(Color.FromArgb(60, ((SolidBrush)solidBrush).Color));
                            graphics.DrawString(ch.ToString(), fontToUse, halfBrush, boldRect1,
                                new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                            graphics.DrawString(ch.ToString(), fontToUse, halfBrush, boldRect2,
                                new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                        }
                    }
                }
            }

            return outBitmap;
        }

        // ============================================================================

        private static Bitmap FlattenTo24bppWhite(Bitmap src)
        {
            var dst = new Bitmap(src.Width, src.Height, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(dst))
            {
                g.Clear(Color.White);
                g.DrawImage(src, 0, 0);
            }
            return dst;
        }

        // ============================================================================

        public static Tuple<string, string> Encrypt(string pathFile, string uploadPathFolder, string folder)
        {
            return EncryptWithType(pathFile, uploadPathFolder, folder, SignType.Signature);
        }

        public static Tuple<string, string> EncryptSignature(string pathFile, string uploadPathFolder, string folder)
        {
            return EncryptWithType(pathFile, uploadPathFolder, folder, SignType.Signature);
        }

        public static Tuple<string, string> EncryptStamp(string pathFile, string uploadPathFolder, string folder)
        {
            return EncryptWithType(pathFile, uploadPathFolder, folder, SignType.Stamp);
        }

        public static Tuple<string, string> EncryptWithType(string pathFile, string uploadPathFolder, string folder, SignType signType)
        {
            try
            {
                pathFile = Path.GetFileName(pathFile);
                string fullPathFile = Path.Combine(uploadPathFolder, folder, pathFile);
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(pathFile);
                string extension = Path.GetExtension(pathFile);

                string typePrefix = signType == SignType.Signature ? "signature" : "stamp";
                string fileName = fileNameWithoutExtension + "_" + typePrefix + "_encrypted" + extension;
                string outputPathFile = Path.Combine(uploadPathFolder, folder, fileName);

                using var bitmap = new Bitmap(fullPathFile);
                int width = bitmap.Width, height = bitmap.Height;
                byte[,] gray = ToGrayscale(bitmap);
                int threshold = OtsuThreshold(gray);

                // choose BG and flatten mode per type
                Color bgColor = (signType == SignType.Signature) ? SignatureBackgroundColor : StampBackgroundColor;
                bool doFlatten = (signType == SignType.Signature) ? FlattenSignatureTo24bpp : FlattenStampTo24bpp;

                Bitmap outBitmap;

                if (signType == SignType.Stamp && EnableAdvancedStampProcessing)
                {
                    outBitmap = ProcessAdvancedStamp(bitmap, gray, threshold, width, height, bgColor);
                }
                else if (signType == SignType.Signature && EnableAdvancedSignatureProcessing)
                {
                    outBitmap = ProcessAdvancedSignature(bitmap, gray, threshold, width, height, bgColor);
                }
                else
                {
                    outBitmap = ProcessTraditional(bitmap, gray, threshold, width, height, signType, bgColor);
                }

                using var imageForSave = doFlatten
                    ? FlattenTo24bppWhite(outBitmap) // only if you deliberately want white background (not used for Signature now)
                    : (Bitmap)outBitmap.Clone();     // keep alpha

                string base64 = ImageToBase64(imageForSave);
                string encrypted = EncryptBase64(base64);

                imageForSave.Save(outputPathFile, ImageFormat.Png);
                outBitmap.Dispose();

                return new Tuple<string, string>(folder + "/" + fileName, encrypted);
            }
            catch
            {
                return null;
            }
        }

        public static bool Compare(string pathFile, string encrypted)
        {
            using var bitmap = new Bitmap(pathFile);
            string base64Compare = ImageToBase64(bitmap);
            string encryptedCompare = EncryptBase64(base64Compare);
            return encryptedCompare == encrypted;
        }

        public static Image<Gray, byte> ResizeWithPadding(Image<Gray, byte> inputImage, int targetWidth, int targetHeight)
        {
            // Keep aspect ratio, center on white canvas
            double scaleW = (double)targetWidth / inputImage.Width;
            double scaleH = (double)targetHeight / inputImage.Height;
            double scale = Math.Min(scaleW, scaleH);

            int resizedWidth = (int)(inputImage.Width * scale);
            int resizedHeight = (int)(inputImage.Height * scale);

            var resizedImage = inputImage.Resize(resizedWidth, resizedHeight, Emgu.CV.CvEnum.Inter.Cubic);

            var outputImage = new Image<Gray, byte>(targetWidth, targetHeight);
            outputImage.SetValue(255); // white background

            int x = (targetWidth - resizedWidth) / 2;
            int y = (targetHeight - resizedHeight) / 2;

            resizedImage.CopyTo(outputImage.GetSubRect(new Rectangle(x, y, resizedWidth, resizedHeight)));
            return outputImage;
        }

        public static double CompareVision(string pathFileSource, string pathFileTarget)
        {
            Image<Gray, byte> image1 = new Image<Gray, byte>(pathFileSource);
            Image<Gray, byte> image2 = new Image<Gray, byte>(pathFileTarget);

            image1 = ResizeWithPadding(image1, 300, 100);
            image2 = ResizeWithPadding(image2, 300, 100);

            Emgu.CV.Features2D.ORB orb = new Emgu.CV.Features2D.ORB();

            VectorOfKeyPoint vectorOfKeyPoint1 = new VectorOfKeyPoint();
            VectorOfKeyPoint vectorOfKeyPoint2 = new VectorOfKeyPoint();

            Mat mat1 = new Mat();
            Mat mat2 = new Mat();

            orb.DetectAndCompute(image1, null, vectorOfKeyPoint1, mat1, false);
            orb.DetectAndCompute(image2, null, vectorOfKeyPoint2, mat2, false);

            if (mat1.IsEmpty || mat2.IsEmpty)
            {
                return 0;
            }

            BFMatcher bFMatcher = new BFMatcher(DistanceType.Hamming);
            VectorOfDMatch matches = new VectorOfDMatch();

            bFMatcher.Match(mat1, mat2, matches);

            double minDist = double.MaxValue;
            foreach (MDMatch mdMatch in matches.ToArray())
            {
                if (mdMatch.Distance < minDist)
                    minDist = mdMatch.Distance;
            }

            VectorOfDMatch goodMatches = new VectorOfDMatch();
            foreach (MDMatch mdMatch in matches.ToArray())
            {
                if (mdMatch.Distance <= Math.Max(2 * minDist, 30))
                    goodMatches.Push(new[] { mdMatch });
            }

            double matchPercent = (double)goodMatches.Size / matches.Size * 100.0;
            return matchPercent;
        }
    }
}
