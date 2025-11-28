using AIDI.Define;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace AIDI.Helpers
{
    public static class StringHelper
    {
        public static string GenerateGmailCode(int length)
        {
            string code = "";

            Random random = new Random();

            for (int i = 0; i < length; i++)
            {
                code += random.Next(0, 10);
            }

            return code;
        }

        public static string ToCamelCase(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return char.ToLower(value[0]) + value.Substring(1);
        }

        public static string RemoveSign4VietnameseString(string value)
        {
            value = string.IsNullOrEmpty(value) ? "" : value;

            for (int i = 1; i < ConfigConstants.VIETNAMESE_SIGNS.Length; i++)
            {
                for (int j = 0; j < ConfigConstants.VIETNAMESE_SIGNS[i].Length; j++)
                    value = value.Replace(ConfigConstants.VIETNAMESE_SIGNS[i][j], ConfigConstants.VIETNAMESE_SIGNS[0][i - 1]);
            }

            return value;
        }

        #region Regex 
        public static string RemoveAccents(this string value)
        {
            string result = new string(value
                .Normalize(System.Text.NormalizationForm.FormD)
                .ToCharArray()
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray());

            return result;
            // the normalization to FormD splits accented letters in letters+accents
            // the rest removes those accents (and other non-spacing characters)
            // and creates a new string from the remaining chars
        }

        public static string RegexReplaceSpace(this string value, string sympol)
        {
            return Regex.Replace(value, @"\s+", sympol);
        }

        public static string RegexReplaceSpaceToUnderscore(this string value)
        {
            return Regex.Replace(value, @"\s+", "_");
        }

        public static string RegexSpecialChar(this string value)
        {
            return Regex.Replace(value, @"(\s+|@|&|'|\(|\)|<|>|#)", "");
        }

        public static string FriendlyUrl(this string value)
        {
            return ReplaceSpecial(value);
        }

        public static string ReplaceSpecial(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            const int maxlen = 500;
            int len = value.Length;
            bool prevdash = false;
            var sb = new StringBuilder(len);
            char c;

            for (int i = 0; i < len; i++)
            {
                c = value[i];

                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                {
                    sb.Append(c);

                    prevdash = false;
                }
                else if (c >= 'A' && c <= 'Z')
                {
                    sb.Append((char)(c | 32));

                    prevdash = false;
                }
                else if (c == ' ' || c == ',' || c == '.' || c == '/' ||
                    c == '\\' || c == '-' || c == '_' || c == '=')
                {
                    if (!prevdash && sb.Length > 0)
                    {
                        sb.Append('-');

                        prevdash = true;
                    }
                }
                else if ((int)c >= 128)
                {
                    int prevlen = sb.Length;

                    sb.Append(c.ToString().RemoveAccents()); // RemapInternationalCharToAscii

                    if (prevlen != sb.Length)
                    {
                        prevdash = false;
                    }
                }

                if (i == maxlen)
                {
                    break;
                }
            }

            if (prevdash)
            {
                return sb.ToString().Substring(0, sb.Length - 1);
            }
            else
            {
                return sb.ToString();
            }
        }

        private static string RemapInternationalCharToAscii(char c)
        {
            string s = c.ToString().ToLowerInvariant();

            if ("áàảãạăắằẳẵặâấầẩẫậ".Contains(s))
            {
                return "a";
            }
            else if ("éèẻẽẹêếềểễệ".Contains(s))
            {
                return "e";
            }
            else if ("íìỉĩị".Contains(s))
            {
                return "i";
            }
            else if ("óòỏõọôốồổỗộơớờởỡợ".Contains(s))
            {
                return "o";
            }
            else if ("úùủũụưứừửữự".Contains(s))
            {
                return "u";
            }
            else if ("ýỳỷỹỵ".Contains(s))
            {
                return "y";
            }
            else if ("đ".Contains(s))
            {
                return "d";
            }
            else
            {
                return "";
            }
        }

        #endregion
        public static List<string> GetNameSpaces()
        {
            return Assembly.GetExecutingAssembly().GetTypes().Where(x => x.IsClass).Select(x => x.Namespace).ToList();
        }

        #region Cryto
        public static string CreateMD5Hash(this string value)
        {
            MD5 md5 = MD5.Create();

            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(value);

            byte[] hashBytes = md5.ComputeHash(inputBytes);

            // Step 2, convert byte array to hex string
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < hashBytes.Length; i++)
            {
                sb.Append(hashBytes[i].ToString("X2"));
            }

            return sb.ToString();
        }

        public static string Encrypt(string clearText, string key)
        {
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);

            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });

                encryptor.Key = pdb.GetBytes(32);

                encryptor.IV = pdb.GetBytes(16);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);

                        cs.Close();
                    }

                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }

            return clearText;
        }

        public static string Decrypt(string cipherText, string key)
        {
            string EncryptionKey = "MAKV2SPBNI99212";

            cipherText = cipherText.Replace(" ", "+");

            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });

                encryptor.Key = pdb.GetBytes(32);

                encryptor.IV = pdb.GetBytes(16);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);

                        cs.Close();
                    }

                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }

            return cipherText;
        }

        public static string EncryptUrl(string key, string plainText)
        {
            byte[] iv = new byte[16];

            byte[] array;

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);

                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                        {
                            streamWriter.Write(plainText);
                        }

                        array = memoryStream.ToArray();
                    }
                }
            }

            return Convert.ToBase64String(array);
        }

        public static string DecryptUrl(string key, string cipherText)
        {
            byte[] iv = new byte[16];

            byte[] buffer = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);

                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream(buffer))
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }
        }

        public static string EncryptParamUrl(string key, string encryptParams)
        {
            return HttpUtility.UrlEncode(EncryptUrl(key, encryptParams));
        }

        public static List<string> DecrypParamUrl(string key, string strDecrypt)
        {
            string descyptString = DecryptUrl(key, strDecrypt);

            List<string> result = descyptString.Split(',').ToList();

            return result;
        }
        #endregion End Cryto

        public static string CreatePin(int count = 6)
        {
            Random random = new Random();

            string pin = random.Next(001000, 999999).ToString("D" + count.ToString());

            return pin;
        }

        public static string ReplaceLast(this string value, string charaters = "")
        {
            if (string.IsNullOrEmpty(charaters))
            {
                return value;
            }

            int index = value.LastIndexOf(charaters);

            return value.Remove(index, charaters.Length);
        }
    }
}
