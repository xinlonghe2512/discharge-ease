using DomainLayer.Entity;

namespace DomainLayer.Interface
{
    public interface IAuditTDG {

        public List<Audit> FetchAllAudit();

        public void AddNewAudit(Audit newAudit);
    }
}
