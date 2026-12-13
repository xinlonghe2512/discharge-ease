using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control
{
    public class DoctorInfoControl: IDoctorInfo
    {
        private readonly IDoctorTDG _doctorTDG;
        private readonly ISecurity _security;

        public DoctorInfoControl(IDoctorTDG doctorTDG, ISecurity security)
        {
            _doctorTDG = doctorTDG;
            _security = security;
        }

        public string RetrieveDoctorFullName(string identifier)
        {
            // Encrypted all of the doctor identifier to search for in the database
            var encryptedIdentifier = _security.EncryptAES128(identifier);

            // Retrieve doctor full name from database based on identifier
            var doctorFullName = _doctorTDG.FetchDoctorByIdentifier(encryptedIdentifier).FullName;

            // Return the decrypted doctor full name
            return _security.DecryptAES128(doctorFullName);
        }
    }
}
