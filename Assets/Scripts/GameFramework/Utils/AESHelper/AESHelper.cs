using System;
using System.Security.Cryptography;

namespace GameFramework.Utils
{
    public static class AESHelper
    {
        private const string Key = "1234567890123456";
        private const string IV = "Value";
        
        private static readonly Aes _aes;

        static AESHelper()
        {
            if (_aes == null)
            {
                _aes = Aes.Create();
                _aes.Key = System.Text.Encoding.UTF8.GetBytes(Key);
                _aes.IV = System.Text.Encoding.UTF8.GetBytes(IV);
            }
        }

        public static string Encrypt(string plainText)
        {
            var encryptor = _aes.CreateEncryptor(_aes.Key, _aes.IV);
            using var ms = new System.IO.MemoryStream();
            using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
            using (var sw = new System.IO.StreamWriter(cs))
            {
                sw.Write(plainText);
            }
            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decrypt(string cipherText)
        {
            var decryptor = _aes.CreateDecryptor(_aes.Key, _aes.IV);
            using var ms = new System.IO.MemoryStream(Convert.FromBase64String(cipherText));
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new System.IO.StreamReader(cs);
            return sr.ReadToEnd();
        }
    }
}