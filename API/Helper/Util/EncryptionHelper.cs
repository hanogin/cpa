using API.Helper.Config;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace API.Helper.Util
{
    public class EncryptionHelper
    {

        private readonly string _encryptionKey;

        public EncryptionHelper(IOptions<EncryptionSettings> encryptionSettings)
        {
            _encryptionKey = encryptionSettings.Value.Key;
        }


        public string Encrypt(string plainText)
        {
            byte[] encryptedBytes;
            byte[] iv;

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(_encryptionKey);
                aesAlg.GenerateIV();
                iv = aesAlg.IV;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                    }
                    encryptedBytes = msEncrypt.ToArray();
                }
            }

            byte[] resultBytes = new byte[iv.Length + encryptedBytes.Length];
            Array.Copy(iv, 0, resultBytes, 0, iv.Length);
            Array.Copy(encryptedBytes, 0, resultBytes, iv.Length, encryptedBytes.Length);

            return Convert.ToBase64String(resultBytes);
        }

        public string Decrypt(string cipherText)
        {
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            byte[] iv = new byte[16]; // Assuming AES IV size is 16 bytes
            byte[] encryptedData = new byte[cipherBytes.Length - iv.Length];
            Array.Copy(cipherBytes, 0, iv, 0, iv.Length);
            Array.Copy(cipherBytes, iv.Length, encryptedData, 0, encryptedData.Length);

            string plaintext = null;

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(_encryptionKey);
                aesAlg.IV = iv;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(encryptedData))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }

            return plaintext;
        }
    }


}
