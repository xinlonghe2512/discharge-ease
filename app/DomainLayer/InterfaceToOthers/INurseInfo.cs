namespace DomainLayer.InterfaceToOthers
{
    public interface INurseInfo
    {
        public List<string> RetrieveListOfNurseIdentifier();

        public string RetrieveNursePreferredService(string identifier);

        public string RetrieveNurseFullName(string identifier);
    }
}
