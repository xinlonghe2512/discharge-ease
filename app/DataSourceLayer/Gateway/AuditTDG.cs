using DomainLayer.Entity;
using DomainLayer.Interface;
using DataSourceLayer.Data;

namespace DataSourceLayer.Gateway
{
    public class AuditTDG : IAuditTDG
    {
        private readonly DataContext _context;

        public AuditTDG(DataContext context)
        {
            _context = context;
        }

        public List<Audit> FetchAllAudit()
        {
            return _context.Audits.ToList();
        }

        public void AddNewAudit(Audit newAudit)
        {
            _context.Audits.Add(newAudit);
            _context.SaveChanges();
        }
    }
}