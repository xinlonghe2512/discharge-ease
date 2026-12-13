using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control
{
    public class PatientCaregiverInfoControl : IPatientCaregiverInfo
    {
        private readonly IPatientCaregiverTDG _patientCaregiverTDG;
        private readonly ISecurity _security;

        public PatientCaregiverInfoControl(IPatientCaregiverTDG patientCaregiverTDG, ISecurity security)
        {
            _patientCaregiverTDG = patientCaregiverTDG;
            _security = security;
        }

        public string RetrievePatientCaregiverFullName(string identifier)
        {
            // Encrypted all of the patient caregiver identifier to search for in the database
            var encryptedIdentifier = _security.EncryptAES128(identifier);

            // Retrieve patient caregiver full name from database based on identifier
            var patientCaregiverFullName = _patientCaregiverTDG.FetchPatientCaregiverByIdentifier(encryptedIdentifier).FullName;

            // Return the patient caregiver full name
            return _security.DecryptAES128(patientCaregiverFullName);
        }
    }
}
