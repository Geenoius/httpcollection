using System;
using System.IO;
using System.Security.Cryptography;

namespace HttpCollection.Common
{
    public class AesHelper
    {
        private readonly string _envKey;
        private readonly string _envIv;
        public AesHelper()
        {

        }
        /// <summary>
        /// 默认从系统环境变量读取
        /// </summary>
        /// <param name="encKey"></param>
        /// <param name="encIv"></param>
        public AesHelper(string encKey, string encIv)
        {
            _envKey = encKey;
            _envIv = encIv;
        }
        public string GenerateKey(int keySizeInBits = 256)
        {
            using (var aes = Aes.Create())
            {
                aes.KeySize = keySizeInBits;
                aes.GenerateKey();
                return Convert.ToBase64String(aes.Key);
            }
        }

        public string GenerateIV(int blockSizeInBits = 128)
        {
            using (var aes = Aes.Create())
            {
                aes.BlockSize = blockSizeInBits;
                aes.GenerateIV();
                return Convert.ToBase64String(aes.IV);
            }
        }

        public string Encrypt(string plainText, string base64Key, string base64IV)
        {
            byte[] key = Convert.FromBase64String(base64Key);
            byte[] iv = Convert.FromBase64String(base64IV);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
        }

        public string Decrypt(string cipherText, string base64Key, string base64IV)
        {
            byte[] key = Convert.FromBase64String(base64Key);
            byte[] iv = Convert.FromBase64String(base64IV);
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (MemoryStream ms = new MemoryStream(cipherBytes))
                {
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 默认从系统环境变量读取加密信息
        /// </summary>
        /// <param name="plainText"></param>
        /// <returns></returns>
        public string EncryptDefault(string plainText)
        {
            if (String.IsNullOrEmpty(_envKey))
            {
                return plainText;
            }
            byte[] key = Convert.FromBase64String(_envKey);
            byte[] iv = Convert.FromBase64String(_envIv);
          
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
        }

        /// <summary>
        /// 默认从系统环境变量读取解密信息
        /// </summary>
        /// <param name="cipherText"></param>
        /// <returns></returns>
        public string DecryptDefault(string cipherText)
        {
            if (String.IsNullOrEmpty(_envKey))
            {
                return cipherText;
            }
            cipherText = cipherText.Replace("ENC:", "");

            byte[] key = Convert.FromBase64String(_envKey);
            byte[] iv = Convert.FromBase64String(_envIv);
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (MemoryStream ms = new MemoryStream(cipherBytes))
                {
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }
    }
}
