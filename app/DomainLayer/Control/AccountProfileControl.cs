using DomainLayer.Entity;
using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control
{
    public class AccountProfileControl
    {
        private readonly IAdministratorTDG _administratorTDG;
        private readonly IDoctorTDG _doctorTDG;
        private readonly INurseTDG _nurseTDG;
        private readonly IPatientTDG _patientTDG;
        private readonly IPatientCaregiverTDG _patientCaregiverTDG;
        private readonly ISecurity _security;

        public AccountProfileControl(IAdministratorTDG administratorTDG, IDoctorTDG doctorTDG, INurseTDG nurseTDG, IPatientTDG patientTDG, IPatientCaregiverTDG patientCaregiverTDG, ISecurity security)
        {
            _administratorTDG = administratorTDG;
            _doctorTDG = doctorTDG;
            _nurseTDG = nurseTDG;
            _patientTDG = patientTDG;
            _patientCaregiverTDG = patientCaregiverTDG;
            _security = security;
        }

        public List<string> RetrieveAccountProfileInfo(string identifier, string selectedRole)
        {
            Account? account = null;

            List<string> accountEditableProfileInfo = new List<string>();

            if (identifier != null && selectedRole != null)
            {
                // Encrypt the identifier with the common key to search the database
                string encryptedIdentifier = _security.EncryptAES128(identifier);

                // Retrieve user from database based on identifier (username/email)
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
            }

            // Check if user exists, add editable profile info into the list
            if (account != null)
            {
                accountEditableProfileInfo.Add(_security.DecryptAES128(account.FullName));
                accountEditableProfileInfo.Add(_security.DecryptAES128(account.Nationality));
                accountEditableProfileInfo.Add(_security.DecryptAES128(account.IdentityNumber));
                accountEditableProfileInfo.Add(_security.DecryptAES128(account.EmailAddress));
                accountEditableProfileInfo.Add(_security.DecryptAES128(account.PhoneNumber));
                accountEditableProfileInfo.Add(_security.DecryptAES128(account.PreferredNotificationPlatform));
            }

            return accountEditableProfileInfo;
        }

        public void UpdateAccountProfileInfo(string identifier, string selectedRole, params object[] args)
        {
            if (identifier != null && selectedRole != null)
            {
                var newAccountFullName = (string)args[0];
                var newAccountEmailAddress = (string)args[1];
                var newAccountPhoneNumber = (string)args[2];
                var newAccountPreferredNotificationPlatform = (string)args[3];

                // Encrypt the identifier with the common key to search the database
                string encryptedIdentifier = _security.EncryptAES128(identifier);

                // Update the account profile info based on the role in the database
                switch (selectedRole)
                {
                    case "Administrator":
                        Administrator administrator = _administratorTDG.FetchAdministratorByIdentifier(encryptedIdentifier);
                        administrator.FullName = _security.EncryptAES128(newAccountFullName);
                        administrator.EmailAddress = _security.EncryptAES128(newAccountEmailAddress);
                        administrator.PhoneNumber = _security.EncryptAES128(newAccountPhoneNumber);
                        administrator.PreferredNotificationPlatform = _security.EncryptAES128(newAccountPreferredNotificationPlatform);
                        _administratorTDG.UpdateAdministrator(administrator);
                        break;

                    case "Doctor":
                        Doctor doctor = _doctorTDG.FetchDoctorByIdentifier(encryptedIdentifier);
                        doctor.FullName = _security.EncryptAES128(newAccountFullName);
                        doctor.EmailAddress = _security.EncryptAES128(newAccountEmailAddress);
                        doctor.PhoneNumber = _security.EncryptAES128(newAccountPhoneNumber);
                        doctor.PreferredNotificationPlatform = _security.EncryptAES128(newAccountPreferredNotificationPlatform);
                        _doctorTDG.UpdateDoctor(doctor);
                        break;

                    case "Nurse":
                        Nurse nurse = _nurseTDG.FetchNurseByIdentifier(encryptedIdentifier);
                        nurse.FullName = _security.EncryptAES128(newAccountFullName);
                        nurse.EmailAddress = _security.EncryptAES128(newAccountEmailAddress);
                        nurse.PhoneNumber = _security.EncryptAES128(newAccountPhoneNumber);
                        nurse.PreferredNotificationPlatform = _security.EncryptAES128(newAccountPreferredNotificationPlatform);
                        _nurseTDG.UpdateNurse(nurse);
                        break;

                    case "Patient":
                        Patient patient = _patientTDG.FetchPatientByIdentifier(encryptedIdentifier);
                        patient.FullName = _security.EncryptAES128(newAccountFullName);
                        patient.EmailAddress = _security.EncryptAES128(newAccountEmailAddress);
                        patient.PhoneNumber = _security.EncryptAES128(newAccountPhoneNumber);
                        patient.PreferredNotificationPlatform = _security.EncryptAES128(newAccountPreferredNotificationPlatform);
                        _patientTDG.UpdatePatient(patient);
                        break;

                    case "PatientCaregiver":
                        PatientCaregiver patientCaregiver = _patientCaregiverTDG.FetchPatientCaregiverByIdentifier(encryptedIdentifier);
                        patientCaregiver.FullName = _security.EncryptAES128(newAccountFullName);
                        patientCaregiver.EmailAddress = _security.EncryptAES128(newAccountEmailAddress);
                        patientCaregiver.PhoneNumber = _security.EncryptAES128(newAccountPhoneNumber);
                        patientCaregiver.PreferredNotificationPlatform = _security.EncryptAES128(newAccountPreferredNotificationPlatform);
                        _patientCaregiverTDG.UpdatePatientCaregiver(patientCaregiver);
                        break;
                }
            }
        }
    }
}
