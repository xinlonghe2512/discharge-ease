namespace DomainLayer.InterfaceToOthers
{
    public interface IAccountProfileInfo
    {
        public string RetrieveAccountFullName(string identifier, string selectedRole);

        public string RetrieveAccountNationality(string identifier, string selectedRole);

        public string RetrieveAccountPhoneNumber(string identifier, string selectedRole);

        public string RetrieveAccountIdentityNumber(string identifier, string selectedRole);

    }
}
