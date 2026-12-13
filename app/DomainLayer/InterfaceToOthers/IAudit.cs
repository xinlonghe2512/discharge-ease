namespace DomainLayer.InterfaceToOthers
{
    public interface IAudit
    {
        public void CreateAuditLog(string actionType, string actionPerformed, string actionDescription, string actionTimestamp, string actionBy);
    }
}
