using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public class CryptUtil
    {
        public static byte[] XorEncrypt(byte[] data, byte[] key)
        {
            byte[] result = new byte[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (byte)(data[i] ^ key[i % key.Length]);
            }

            return result;
        }

        public static string EncryptAES2(string value, string secretKey)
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
                    streamWriter.Write(value);

                    streamWriter.Flush();

                    cryptoStream.FlushFinalBlock();

                    return Convert.ToBase64String(memoryStream.ToArray());
                }
            }
        }

        public static string DecryptAES2(string valueHash, string secretKey)
        {
            using (Aes aes = Aes.Create())
            {
                byte[] keyBytes = SHA256.HashData(Encoding.UTF8.GetBytes(secretKey));

                aes.Key = keyBytes;
                aes.IV = keyBytes.Take(16).ToArray();

                ICryptoTransform iCryptoTransform = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(valueHash)))
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, iCryptoTransform, CryptoStreamMode.Read))
                using (StreamReader streamReader = new StreamReader(cryptoStream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }

        public static string EncryptXor(string data, int minuteExpire, string secretKey)
        {
            string payload = $"{data}|{DateTime.UtcNow.AddMinutes(minuteExpire).Ticks}|{Guid.NewGuid()}";

            byte[] tokenBytes = Encoding.UTF8.GetBytes(payload);

            byte[] keyBytes = Encoding.UTF8.GetBytes(secretKey);

            string encrypted = Convert.ToBase64String(CryptUtil.XorEncrypt(tokenBytes, keyBytes));

            string publicToken = Uri.EscapeDataString(encrypted);

            return publicToken;
        }

        public static string DecryptXor(string publicToken, string secretKey)
        {
            string decoded = Uri.UnescapeDataString(publicToken);

            byte[] encryptedBytes = Convert.FromBase64String(decoded);

            byte[] keyBytes = Encoding.UTF8.GetBytes(secretKey);

            byte[] decryptedBytes = CryptUtil.XorEncrypt(encryptedBytes, keyBytes); // XOR lại để giải mã

            return Encoding.UTF8.GetString(decryptedBytes);
        }

        public static string GetRawDataFromXor(string publicToken, string secretKey)
        {
            string rawData = DecryptXor(publicToken, secretKey);

            if (string.IsNullOrEmpty(rawData))
            {
                return null;
            }

            return rawData;
        }

        public static Tuple<int, string> CheckValidXor(string publicToken, int minuteExpire, string secretKey)
        {
            if (string.IsNullOrEmpty(publicToken))
            {
                return new Tuple<int, string>(-1, "Public token is required");
            }

            try
            {
                string rawData = GetRawDataFromXor(publicToken, secretKey);

                if (string.IsNullOrEmpty(rawData))
                {
                    return new Tuple<int, string>(-2, "Public token invalid");
                }

                string[] datas = rawData.Split('|');

                if (datas.Length < 2)
                {
                    return new Tuple<int, string>(-2, "Public token invalid");
                }

                string dataFirst = datas[0];

                if (string.IsNullOrEmpty(dataFirst))
                {
                    return new Tuple<int, string>(-2, "Public token invalid");
                }

                string dataTime = datas[1];

                if (string.IsNullOrEmpty(dataTime))
                {
                    return new Tuple<int, string>(-2, "Public token invalid");
                }

                long ticks = 0;

                if (!long.TryParse(dataTime, out ticks))
                {
                    return new Tuple<int, string>(-2, "Public token invalid");
                }

                try
                {
                    DateTime dateTime = new DateTime(ticks, DateTimeKind.Utc);

                    DateTime localTime = dateTime.ToLocalTime();

                    DateTime now = DateTime.Now;

                    if ((now - localTime).TotalMinutes > minuteExpire)
                    {
                        return new Tuple<int, string>(-2, "Public token invalid");
                    }

                    return new Tuple<int, string>(0, dataFirst);
                }
                catch 
                {
                    return new Tuple<int, string>(-2, "Public token invalid");
                }
            } 
            catch 
            {
                return new Tuple<int, string>(-2, "Public token invalid");
            }
        }
    }
}
