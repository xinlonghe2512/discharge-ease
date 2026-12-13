using DomainLayer.Entity;
using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control
{
    public class AuditControl : IAudit
    {
        private readonly IAuditTDG _auditTDG;
        private readonly ISecurity _security;

        public AuditControl(IAuditTDG auditTDG, ISecurity security)
        {
            _auditTDG = auditTDG;
            _security = security;
        }

        public void CreateAuditLog(string actionType, string actionPerformed, string actionDescription, string actionTimestamp, string actionBy)
        {
            // Encrypted all of the audit properties
            var encryptedActionType = _security.EncryptAES128(actionType);
            var encryptedActionPerformed = _security.EncryptAES128(actionPerformed);
            var encryptedActionDescription = _security.EncryptAES128(actionDescription);
            var encryptedActionTimestamp = _security.EncryptAES128(actionTimestamp);
            var encryptedActionBy = _security.EncryptAES128(actionBy);

            Audit newAudit = new Audit();
            newAudit.SetAuditDetails(encryptedActionType, encryptedActionPerformed, encryptedActionDescription, encryptedActionTimestamp, encryptedActionBy);
            _auditTDG.AddNewAudit(newAudit);
        }
    }
}
