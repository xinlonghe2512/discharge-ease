using DomainLayer.Entity;
using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control
{
    public class AuditAdminControl : IAuditAdmin
    {
        private readonly IAuditTDG _auditTDG;
        private readonly ISecurity _security;

        public AuditAdminControl(IAuditTDG auditTDG, ISecurity security)
        {
            _auditTDG = auditTDG;
            _security = security;
        }

        public List<Audit> RetrieveAllAuditLogs()
        {
            // Retrieve all audit logs from the database
            List<Audit> auditLogs = _auditTDG.FetchAllAudit();

            List<Audit> decryptedAuditLogs = new List<Audit>();

            // Decrypt each property in the list
            foreach (var auditLog in auditLogs)
            {
                var decryptedAuditLog = new Audit
                {
                    // Decrypt each property individually
                    ActionType = _security.DecryptAES128(auditLog.ActionType),
                    ActionPerformed = _security.DecryptAES128(auditLog.ActionPerformed),
                    ActionDescription = _security.DecryptAES128(auditLog.ActionDescription),
                    ActionBy = _security.DecryptAES128(auditLog.ActionBy),
                    ActionTimestamp = _security.DecryptAES128(auditLog.ActionTimestamp),
                };

                // Populate the decrypted audit log in the new list created
                decryptedAuditLogs.Add(decryptedAuditLog);
            }

            return decryptedAuditLogs;
        }
    }
}
