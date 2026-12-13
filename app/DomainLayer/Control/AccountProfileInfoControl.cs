using DomainLayer.Entity;
using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control
{
    public class AccountProfileInfoControl : IAccountProfileInfo
    {
        private readonly IAdministratorTDG _administratorTDG;
        private readonly IDoctorTDG _doctorTDG;
        private readonly INurseTDG _nurseTDG;
        private readonly IPatientTDG _patientTDG;
        private readonly IPatientCaregiverTDG _patientCaregiverTDG;
        private readonly ISecurity _security;

        public AccountProfileInfoControl(IAdministratorTDG administratorTDG, IDoctorTDG doctorTDG, INurseTDG nurseTDG, IPatientTDG patientTDG, IPatientCaregiverTDG patientCaregiverTDG, ISecurity security)
        {
            _administratorTDG = administratorTDG;
            _doctorTDG = doctorTDG;
            _nurseTDG = nurseTDG;
            _patientTDG = patientTDG;
            _patientCaregiverTDG = patientCaregiverTDG;
            _security = security;
        }

        public string RetrieveAccountFullName(string identifier, string selectedRole)
        {
            Account? account = null;

            // Retrieve the account full name based on the role in the database
            switch (selectedRole)
            {
                case "Administrator":
                    account = _administratorTDG.FetchAdministratorByIdentifier(identifier);
                    break;

                case "Doctor":
                    account = _doctorTDG.FetchDoctorByIdentifier(identifier);
                    break;

                case "Nurse":
                    account = _nurseTDG.FetchNurseByIdentifier(identifier);
                    break;

                case "Patient":
                    account = _patientTDG.FetchPatientByIdentifier(identifier);
                    break;

                case "PatientCaregiver":
                    account = _patientCaregiverTDG.FetchPatientCaregiverByIdentifier(identifier);
                    break;
            }

            // Decrpy the account identity using the common key
            if (account != null)
            {
                return _security.DecryptAES128(account.FullName);
            }

            else
            {
                return string.Empty;
            }
        }

        public string RetrieveAccountNationality(string identifier, string selectedRole)
        {
            Account? account = null;

            switch (selectedRole)
            {
                case "Administrator":
                    account = _administratorTDG.FetchAdministratorByIdentifier(identifier);
                    break;

                case "Doctor":
                    account = _doctorTDG.FetchDoctorByIdentifier(identifier);
                    break;

                case "Nurse":
                    account = _nurseTDG.FetchNurseByIdentifier(identifier);
                    break;

                case "Patient":
                    account = _patientTDG.FetchPatientByIdentifier(identifier);
                    break;

                case "PatientCaregiver":
                    account = _patientCaregiverTDG.FetchPatientCaregiverByIdentifier(identifier);
                    break;
            }

            // Decrpy the account identity using the common key
            if (account != null)
            {
                return _security.DecryptAES128(account.Nationality);
            }

            else
            {
                return string.Empty;
            }
        }

        public string RetrieveAccountPhoneNumber(string identifier, string selectedRole)
        {
            Account? account = null;

            // Retrieve the account full name based on the role in the database
            switch (selectedRole)
            {
                case "Administrator":
                    account = _administratorTDG.FetchAdministratorByIdentifier(identifier);
                    break;

                case "Doctor":
                    account = _doctorTDG.FetchDoctorByIdentifier(identifier);
                    break;

                case "Nurse":
                    account = _nurseTDG.FetchNurseByIdentifier(identifier);
                    break;

                case "Patient":
                    account = _patientTDG.FetchPatientByIdentifier(identifier);
                    break;

                case "PatientCaregiver":
                    account = _patientCaregiverTDG.FetchPatientCaregiverByIdentifier(identifier);
                    break;
            }

            // Decrpy the account identity using the common key
            if (account != null)
            {
                return _security.DecryptAES128(account.PhoneNumber);
            }

            else
            {
                return string.Empty;
            }
        }

        public string RetrieveAccountIdentityNumber(string identifier, string selectedRole)
        {
            Account? account = null;

            // Retrieve the account identity number based on the role in the database
            switch (selectedRole)
            {
                case "Administrator":
                    account = _administratorTDG.FetchAdministratorByIdentifier(identifier);
                    break;

                case "Doctor":
                    account = _doctorTDG.FetchDoctorByIdentifier(identifier);
                    break;

                case "Nurse":
                    account = _nurseTDG.FetchNurseByIdentifier(identifier);
                    break;

                case "Patient":
                    account = _patientTDG.FetchPatientByIdentifier(identifier);
                    break;

                case "PatientCaregiver":
                    account = _patientCaregiverTDG.FetchPatientCaregiverByIdentifier(identifier);
                    break;
            }

            // Decrpy the account identity using the common key
            if (account != null)
            {
                return _security.DecryptAES128(account.IdentityNumber);
            }

            else
            {
                return string.Empty;
            }
        }
    }
}
