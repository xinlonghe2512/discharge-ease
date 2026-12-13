using DomainLayer.Entity;

namespace DomainLayer.Interface
{
    public interface IAuditAdmin
    {
        public List<Audit> RetrieveAllAuditLogs();
    }
}
