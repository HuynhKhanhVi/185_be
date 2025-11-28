using AIDI.Define;
using Google.Protobuf.WellKnownTypes;
using Renci.SshNet.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public class PasswordUtil
    {
        public static string CreateMD5Hash(string password)
        {
            MD5 md5 = MD5.Create();

            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(password);

            byte[] hashBytes = md5.ComputeHash(inputBytes);

            // Step 2, convert byte array to hex string
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < hashBytes.Length; i++)
            {
                sb.Append(hashBytes[i].ToString("X2"));
            }

            return sb.ToString();
        }

        public static string EncryptAES2(string password, string secretKey)
        {
            using (Aes aes = Aes.Create())
            {
                // Tạo key và IV từ secret key
                byte[] keyBytes = SHA256.HashData(Encoding.UTF8.GetBytes(secretKey));

                aes.Key = keyBytes;

                aes.IV = keyBytes.Take(16).ToArray(); // Lấy 16 byte đầu làm IV

                ICryptoTransform iCryptoTransform = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, iCryptoTransform, CryptoStreamMode.Write))
                using (StreamWriter streamWriter = new StreamWriter(cryptoStream))
                {
                    streamWriter.Write(password);

                    streamWriter.Flush();

                    cryptoStream.FlushFinalBlock();

                    return Convert.ToBase64String(memoryStream.ToArray());
                }
            }
        }

        public static string DecryptAES2(string passwordHash, string secretKey)
        {
            using (Aes aes = Aes.Create())
            {
                byte[] keyBytes = SHA256.HashData(Encoding.UTF8.GetBytes(secretKey));

                aes.Key = keyBytes;
                aes.IV = keyBytes.Take(16).ToArray();

                ICryptoTransform iCryptoTransform = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(passwordHash)))
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, iCryptoTransform, CryptoStreamMode.Read))
                using (StreamReader streamReader = new StreamReader(cryptoStream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }

        public static bool CheckValid(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return false;
            }

            if (password.Length < ConfigConstants.Password.MIN_LENGTH)
            {
                return false;
            }

            int validNumber = 0;

            for (int i = 0; i < password.Length; i++)
            {
                if (Constants.NUMBERS.FirstOrDefault(p => p.ToString() == password[i].ToString()) != null)
                {
                    validNumber++;

                    if (validNumber >= ConfigConstants.Password.NUMBER_MIN_LENGTH)
                    {
                        break;
                    }
                }
            }

            if (validNumber < ConfigConstants.Password.NUMBER_MIN_LENGTH)
            {
                return false;
            }

            int validWordUpper = 0;

            for (int i = 0; i < password.Length; i++)
            {
                if (Constants.WORDS.FirstOrDefault(p => p.ToUpper().ToString() == password[i].ToString()) != null)
                {
                    validWordUpper++;

                    if (validWordUpper >= ConfigConstants.Password.WORD_UPPER_MIN_LENGTH)
                    {
                        break;
                    }
                }
            }

            if (validWordUpper < ConfigConstants.Password.WORD_UPPER_MIN_LENGTH)
            {
                return false;
            }

            int validWordLower = 0;

            for (int i = 0; i < password.Length; i++)
            {
                if (Constants.WORDS.FirstOrDefault(p => p.ToLower().ToString() == password[i].ToString()) != null)
                {
                    validWordLower++;

                    if (validWordLower >= ConfigConstants.Password.WORD_LOWER_MIN_LENGTH)
                    {
                        break;
                    }
                }
            }

            if (validWordLower < ConfigConstants.Password.WORD_LOWER_MIN_LENGTH)
            {
                return false;
            }

            int validSpecialCharacter = 0;

            for (int i = 0; i < password.Length; i++)
            {
                if (Constants.SPECIAL_CHARACTER_PASSWORDS.FirstOrDefault(p => p.ToString() == password[i].ToString()) != null)
                {
                    validSpecialCharacter++;

                    if (validSpecialCharacter >= ConfigConstants.Password.SPECIAL_CHARACTER_MIN_LENGTH)
                    {
                        break;
                    }
                }
            }

            if (validSpecialCharacter < ConfigConstants.Password.SPECIAL_CHARACTER_MIN_LENGTH)
            {
                return false;
            }

            return true;
        }
    }
}
