namespace DomainLayer.InterfaceToOthers
{
    public interface IAccountNotificationInfo
    {
        public string RetrieveAccountEmailAddress(string identifier, string selectedRole);

        public string RetrieveAccountPhoneNumber(string identifier, string selectedRole);

        public string RetrieveAccountNotificationPlatform(string identifier, string selectedRole);
    }
}
