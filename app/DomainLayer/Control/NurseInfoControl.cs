using DomainLayer.Entity;
using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control
{
    public class NurseInfoControl : INurseInfo
    {
        private readonly INurseTDG _nurseTDG;
        private readonly ISecurity _security;

        public NurseInfoControl(INurseTDG nurseTDG, ISecurity security)
        {
            _nurseTDG = nurseTDG;
            _security = security;
        }

        public List<string> RetrieveListOfNurseIdentifier() {

            List<string> allNurseIdentifier = new List<string>();
            List<Nurse> listOfExistingNurses = _nurseTDG.FetchAllNurses();

            // Iterate through the list of existing nurses
            foreach (Nurse nurse in listOfExistingNurses)
            {
                // Decrypt the identifier using common key
                var decryptedIdentifier = _security.DecryptAES128(nurse.Identifier);

                // Add the decrypted identifier of each nurse to the new list
                allNurseIdentifier.Add(decryptedIdentifier);
            }

            return allNurseIdentifier;
        }

        public string RetrieveNursePreferredService(string identifier)
        {
            // Encrypted all of the nurse identifier to search for in the database
            var encryptedIdentifier = _security.EncryptAES128(identifier);

            // Retrieve nurse preferred service from database based on identifier
            var nursePreferredService = _nurseTDG.FetchNurseByIdentifier(encryptedIdentifier).PreferredService;

            // Return the decrypted nurse preferred service
            return _security.DecryptAES128(nursePreferredService);
        }

        public string RetrieveNurseFullName(string identifier)
        {
            // Encrypted all of the nurse identifier to search for in the database
            var encryptedIdentifier = _security.EncryptAES128(identifier);

            // Retrieve nurse full name from database based on identifier
            var nurseFullName = _nurseTDG.FetchNurseByIdentifier(encryptedIdentifier).FullName;

            // Return the decrypted nurse full name
            return _security.DecryptAES128(nurseFullName);
        }
    }
}
