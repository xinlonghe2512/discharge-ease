using DomainLayer.Entity;
using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control
{
    public class AccountCredentialControl
    {
        private readonly IAdministratorTDG _administratorTDG;
        private readonly IDoctorTDG _doctorTDG;
        private readonly INurseTDG _nurseTDG;
        private readonly IPatientTDG _patientTDG;
        private readonly IPatientCaregiverTDG _patientCaregiverTDG;
        private readonly ISecurity _security;

        public AccountCredentialControl(IAdministratorTDG administratorTDG, IDoctorTDG doctorTDG, INurseTDG nurseTDG, IPatientTDG patientTDG, IPatientCaregiverTDG patientCaregiverTDG, ISecurity security)
        {
            _administratorTDG = administratorTDG;
            _doctorTDG = doctorTDG;
            _nurseTDG = nurseTDG;
            _patientTDG = patientTDG;
            _patientCaregiverTDG = patientCaregiverTDG;
            _security = security;
        }

        public bool AuthenticateUsingAccount(string identifier, string password, string selectedRole)
        {
            Account? account = null;

            // Encrypt the given identifier with the common key to search the database
            string encryptedIdentifier = _security.EncryptAES128(identifier);

            // Retrieve user based on their role from database based on encrypted identifier 
            switch (selectedRole)
            {
                case "Administrator":
                    account = _administratorTDG.FetchAdministratorByIdentifier(encryptedIdentifier);
                    break;

                case "Doctor":
                    account = _doctorTDG.FetchDoctorByIdentifier(encryptedIdentifier);
                    break;

                case "Nurse":
                    account = _nurseTDG.FetchNurseByIdentifier(encryptedIdentifier);
                    break;

                case "Patient":
                    account = _patientTDG.FetchPatientByIdentifier(encryptedIdentifier);
                    break;

                case "PatientCaregiver":
                    account = _patientCaregiverTDG.FetchPatientCaregiverByIdentifier(encryptedIdentifier);
                    break;
            }

            // Compute hash of the provided password
            string hashedPasswordToCheck = _security.ComputeSHA256Hash(password);

            // Check if user exists and password's hash matches
            if (account != null && hashedPasswordToCheck == (string)account.GetAccountDetails()["Password"])
            {
                return true;
            }
            
            return false;
        }

        public void UpdateAccountPassword(string identifier, string newPassword, string selectedRole)
        {
            // Compute hash of the provided password
            string hashedNewPassword = _security.ComputeSHA256Hash(newPassword);

            // Update the new hashed password for the account based on their role in the database
            switch (selectedRole)
            {
                case "Administrator":
                    Administrator administrator = _administratorTDG.FetchAdministratorByIdentifier(identifier);
                    administrator.Password = hashedNewPassword;
                    _administratorTDG.UpdateAdministrator(administrator);
                    break;

                case "Doctor":
                    Doctor doctor = _doctorTDG.FetchDoctorByIdentifier(identifier);
                    doctor.Password = hashedNewPassword;
                    _doctorTDG.UpdateDoctor(doctor);
                    break;

                case "Nurse":
                    Nurse nurse = _nurseTDG.FetchNurseByIdentifier(identifier);
                    nurse.Password = hashedNewPassword;
                    _nurseTDG.UpdateNurse(nurse);
                    break;

                case "Patient":
                    Patient patient = _patientTDG.FetchPatientByIdentifier(identifier);
                    patient.Password = hashedNewPassword;
                    _patientTDG.UpdatePatient(patient);
                    break;

                case "PatientCaregiver":
                    PatientCaregiver patientCaregiver = _patientCaregiverTDG.FetchPatientCaregiverByIdentifier(identifier);
                    patientCaregiver.Password = hashedNewPassword;
                    _patientCaregiverTDG.UpdatePatientCaregiver(patientCaregiver);
                    break;
            }
        }
    }
}
