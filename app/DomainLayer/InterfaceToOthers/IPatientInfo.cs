namespace DomainLayer.InterfaceToOthers
{
    public interface IPatientInfo
    {
        public List<string> RetrieveListOfPatientIdentifier();

        public string RetrievePatientFullName(string identifier);
    }
}
