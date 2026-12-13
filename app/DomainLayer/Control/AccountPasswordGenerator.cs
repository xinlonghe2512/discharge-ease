using System.Security.Cryptography;
using DomainLayer.Interface;

namespace DomainLayer.Control
{
    public class AccountPasswordGenerator : IAccountPasswordGenerator
    {
        private const string validCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";

        public string GenerateRandomAccountPassword()
        {
            int length = 12;

            char[] password = new char[length];
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] randomBytes = new byte[length * 4]; // 4 bytes per char to cover the full range of validChars
                rng.GetBytes(randomBytes);
                for (int i = 0; i < length; i++)
                {
                    uint randomInt = BitConverter.ToUInt32(randomBytes, i * 4);
                    password[i] = validCharacters[(int)(randomInt % (uint)validCharacters.Length)];
                }
            }

            return new string(password);
        }
    }
}
