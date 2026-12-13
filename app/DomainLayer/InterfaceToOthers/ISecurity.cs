namespace DomainLayer.InterfaceToOthers
{
    public interface ISecurity
    {
        public string EncryptAES128(string plainText);

        public string DecryptAES128(string cipherText);

        public string ComputeSHA256Hash(string input);
    }
}
