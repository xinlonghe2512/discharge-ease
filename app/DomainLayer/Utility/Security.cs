using System.Diagnostics;
using System.Text;
using System.Security.Cryptography;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Utility
{
    public class Security : ISecurity
    {
        // For simulation purposes, the encryption key is stored here.
        private const string _key = "DischargeEase";

        // Encrypt using AES-128
        public string EncryptAES128(string plainText)
        {
            using (Aes aesAlg = Aes.Create())
            {
                // AES128 key size is 16 bytes
                aesAlg.Key = Encoding.UTF8.GetBytes(ComputeSHA256Hash(_key).Substring(0, 16));

                // AES initialization vector size is also 16 bytes
                aesAlg.IV = new byte[16];

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                        return Convert.ToBase64String(msEncrypt.ToArray());
                    }
                }
            }
        }

        // Decrypt using AES-128
        public string DecryptAES128(string cipherText)
        {
            using (Aes aesAlg = Aes.Create())
            {
                // AES128 key size is 16 bytes
                aesAlg.Key = Encoding.UTF8.GetBytes(ComputeSHA256Hash(_key).Substring(0, 16));

                // AES initialization vector size is also 16 bytes
                aesAlg.IV = new byte[16];

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(cipherText)))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }
        
        // Compute hash using SHA-256
        public string ComputeSHA256Hash(string input)
        {
            try
            {
                // Compute hash of the provided input
                byte[] hashedBytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));

                // Convert byte array to string representation of hash
                StringBuilder builder = new();
                for (int i = 0; i < hashedBytes.Length; i++)
                {
                    builder.Append(hashedBytes[i].ToString("x2"));
                }
                return builder.ToString();
            }

            catch (Exception ex)
            {
                // Log any exceptions that occur during hash computation
                Debug.WriteLine("Error computing SHA256 hash: " + ex.Message);
                return null; // or throw an exception if you prefer
            }
        }
    }
}
