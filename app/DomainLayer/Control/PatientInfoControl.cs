using DomainLayer.Entity;
using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control
{
    public class PatientInfoControl : IPatientInfo
    {
        private readonly IPatientTDG _patientTDG;
        private readonly ISecurity _security;

        public PatientInfoControl(IPatientTDG patientTDG, ISecurity security)
        {
            _patientTDG = patientTDG;
            _security = security;
        }

        public List<string> RetrieveListOfPatientIdentifier()
        {
            List<string> allPatientIdentifier = new List<string>();
            List<Patient> listOfExistingPatient = _patientTDG.FetchAllPatients();

            // Iterate through the list of existing nurses
            foreach (Patient patient in listOfExistingPatient)
            {
                // Decrypt the identifier using common key
                var decryptedIdentifier = _security.DecryptAES128(patient.Identifier);

                // Add the decrypted identifier of each nurse to the new list
                allPatientIdentifier.Add(decryptedIdentifier);
            }

            return allPatientIdentifier;
        }

        public string RetrievePatientFullName(string identifier)
        {
            var encryptedIdentifier = _security.EncryptAES128(identifier);

            return _security.DecryptAES128(_patientTDG.FetchPatientByIdentifier(encryptedIdentifier).FullName);
        }
    }
}
