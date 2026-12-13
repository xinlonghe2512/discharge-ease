using DomainLayer.Entity;
using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control
{
    public class NurseDashboardControl : INurseDashboard
    {
        private readonly INurseTDG _nurseTDG;
        private readonly ISecurity _security;

        public NurseDashboardControl(INurseTDG nurseTDG, ISecurity security)
        {
            _nurseTDG = nurseTDG;
            _security = security;
        }

        public void UpdateNursePreferredService(string identifier, string newPreferredService)
        {
            // Encrypted all of the nurse identifier to search for in the database
            var encryptedIdentifier = _security.EncryptAES128(identifier);

            // Retrieve Nurse from the database using the identifier
            Nurse existingNurse = _nurseTDG.FetchNurseByIdentifier(encryptedIdentifier);

            // Encrypted the nurse preferred service before updating it in the database
            existingNurse.PreferredService = _security.EncryptAES128(newPreferredService);
            _nurseTDG.UpdateNurse(existingNurse);
        }
    }
}
