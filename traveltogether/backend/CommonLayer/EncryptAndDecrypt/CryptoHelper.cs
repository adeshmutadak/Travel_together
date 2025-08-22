using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CommonLayer.EncryptAndDecrypt
{
    public class CryptoHelper:ICryptoHelper
    {


        private  readonly string SecretKey = "AdiiKaProject";  // move this to appsettings

        public  string Encrypt(string plainText)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(SecretKey.Substring(0, 16));
            using Aes aes = Aes.Create();
            aes.Key = keyBytes;
            aes.IV = keyBytes;

            ICryptoTransform encryptor = aes.CreateEncryptor();
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] encrypted = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            return Convert.ToBase64String(encrypted);
        }

        public string Decrypt(string encryptedText)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(SecretKey.Substring(0, 16));
            using Aes aes = Aes.Create();
            aes.Key = keyBytes;
            aes.IV = keyBytes;

            ICryptoTransform decryptor = aes.CreateDecryptor();
            byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
            byte[] decrypted = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
