using DomainLayer.Entity;
using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control
{
    public class AdministratorManagementControl
    {
        private readonly IAdministratorTDG _administratorTDG;
        private readonly IDoctorTDG _doctorTDG;
        private readonly INurseTDG _nurseTDG;
        private readonly IPatientTDG _patientTDG;
        private readonly IPatientCaregiverTDG _patientCaregiverTDG;
        private readonly IAuditAdmin _auditAdmin;
        private readonly IAudit _audit;
        private readonly IAccountPasswordGenerator _accountPasswordGenerator;
        private readonly ISecurity _security;

        public AdministratorManagementControl(IAdministratorTDG administratorTDG, IDoctorTDG doctorTDG, INurseTDG nurseTDG, IPatientTDG patientTDG, IPatientCaregiverTDG patientCaregiverTDG, IAuditAdmin auditAdmin, IAudit audit, IAccountPasswordGenerator accountPasswordGenerator, ISecurity security)
        {
            _administratorTDG = administratorTDG;
            _patientTDG = patientTDG;
            _doctorTDG = doctorTDG;
            _nurseTDG = nurseTDG;
            _patientTDG = patientTDG;
            _patientCaregiverTDG = patientCaregiverTDG;
            _auditAdmin = auditAdmin;
            _audit = audit;
            _accountPasswordGenerator = accountPasswordGenerator;
            _security = security;
        }

        public List<KeyValuePair<string, Account>> RetrieveAllAccounts(string adminIdentifier)
        {
            var flattenedAccounts = new List<KeyValuePair<string, Account>>();
            var listOfAccountsWithType = new Dictionary<string, List<Account>>();

            // Encrypt the searched identifier with the common key to search the database
            var encryptedIdentifier = _security.EncryptAES128(adminIdentifier);

            // Retrieve all of the users from the database
            listOfAccountsWithType["Administrator"] = new List<Account>(_administratorTDG.FetchAllAdministrators());
            listOfAccountsWithType["Doctor"] = new List<Account>(_doctorTDG.FetchAllDoctors());
            listOfAccountsWithType["Nurse"] = new List<Account>(_nurseTDG.FetchAllNurses());
            listOfAccountsWithType["Patient"] = new List<Account>(_patientTDG.FetchAllPatients());
            listOfAccountsWithType["PatientCaregiver"] = new List<Account>(_patientCaregiverTDG.FetchAllPatientCaregivers());

            // Filter out the administrator whose identifier matches adminIdentifier
            listOfAccountsWithType["Administrator"] = listOfAccountsWithType["Administrator"]
                // Prevent administrators from searching for themselves by excluding their identifier from it
                .Where(account => account.Identifier != encryptedIdentifier)
                .ToList();

            // Decrypt the properties of each account with the common key
            foreach (var kvp in listOfAccountsWithType)
            {
                foreach (var account in kvp.Value)
                {
                    account.Identifier = _security.DecryptAES128(account.Identifier);
                    account.FullName = _security.DecryptAES128(account.FullName);
                    account.Nationality = _security.DecryptAES128(account.Nationality);
                    account.EmailAddress = _security.DecryptAES128(account.EmailAddress);
                    account.PhoneNumber = _security.DecryptAES128(account.PhoneNumber);
                }
            }

            // Flatten the dictionary into a list of KeyValuePairs
            flattenedAccounts = listOfAccountsWithType
                .SelectMany(kv => kv.Value.Select(account => new KeyValuePair<string, Account>(kv.Key, account)))
                .ToList();

            return flattenedAccounts;
        }

        public List<KeyValuePair<string, Account>> RetrieveAccountsByIdentifier(string searchedIdentifier)
        {
            var flattenedAccounts = new List<KeyValuePair<string, Account>>();
            var listOfAccountsWithType = new Dictionary<string, List<Account>>();

            // Encrypt the searched identifier with the common key to search the database
            var encryptedIdentifer = _security.EncryptAES128(searchedIdentifier);

            if (searchedIdentifier != null)
            {
                listOfAccountsWithType["Administrator"] = new List<Account>(_administratorTDG.FetchAllAdministrators());
                listOfAccountsWithType["Doctor"] = new List<Account>(_doctorTDG.FetchAllDoctors());
                listOfAccountsWithType["Nurse"] = new List<Account>(_nurseTDG.FetchAllNurses());
                listOfAccountsWithType["Patient"] = new List<Account>(_patientTDG.FetchAllPatients());
                listOfAccountsWithType["PatientCaregiver"] = new List<Account>(_patientCaregiverTDG.FetchAllPatientCaregivers());

                // Filter accounts by identifier
                foreach (var role in listOfAccountsWithType.Keys.ToList())
                {
                    listOfAccountsWithType[role] = listOfAccountsWithType[role]
                        // Prevent administrators from searching for themselves by excluding their identifier from it
                        .Where(account => !string.IsNullOrEmpty(searchedIdentifier) && account.Identifier == encryptedIdentifer)
                        .ToList();
                }

                // Decrypt the properties of each account using the common key
                foreach (var kvp in listOfAccountsWithType)
                {
                    foreach (var account in kvp.Value)
                    {
                        account.Identifier = _security.DecryptAES128(account.Identifier);
                        account.FullName = _security.DecryptAES128(account.FullName);
                        account.Nationality = _security.DecryptAES128(account.Nationality);
                        account.EmailAddress = _security.DecryptAES128(account.EmailAddress);
                        account.PhoneNumber = _security.DecryptAES128(account.PhoneNumber);
                    }
                }

                // Flatten the dictionary into a list of KeyValuePairs
                flattenedAccounts = listOfAccountsWithType.SelectMany(kv => kv.Value.Select(account => new KeyValuePair<string, Account>(kv.Key, account))).ToList();
            }

            return flattenedAccounts;
        }

        public void ResetAccountPassword(string identifier, string selectedRole, string resetBy)
        {
            var emailAddress = "";

            // Generate random password
            var newPassword = _accountPasswordGenerator.GenerateRandomAccountPassword();

            // Compute hash of the provided password
            string hashedNewPassword = _security.ComputeSHA256Hash(newPassword);

            // Encrypt the identifier with the common key to search the database
            string encryptedIdentifier = _security.EncryptAES128(identifier);

            switch (selectedRole)
            {
                case "Administrator":
                    // Reset password for administrator account
                    Administrator administrator = _administratorTDG.FetchAdministratorByIdentifier(encryptedIdentifier);
                    administrator.Password = hashedNewPassword;
                    emailAddress = administrator.EmailAddress;
                    _administratorTDG.UpdateAdministrator(administrator);

                    // Insert audit log once password reset
                    CreateAccountPasswordResetAuditLog(identifier, selectedRole, resetBy);

                    break;

                case "Doctor":
                    // Update password for doctor account
                    Doctor doctor = _doctorTDG.FetchDoctorByIdentifier(encryptedIdentifier);
                    doctor.Password = hashedNewPassword;
                    emailAddress = doctor.EmailAddress;
                    _doctorTDG.UpdateDoctor(doctor);

                    // Insert audit log once password reset
                    CreateAccountPasswordResetAuditLog(identifier, selectedRole, resetBy);

                    break;

                case "Nurse":
                    // Update password for nurse account
                    Nurse nurse = _nurseTDG.FetchNurseByIdentifier(encryptedIdentifier);
                    nurse.Password = hashedNewPassword;
                    emailAddress = nurse.EmailAddress;
                    _nurseTDG.UpdateNurse(nurse);

                    // Insert audit log once password reset
                    CreateAccountPasswordResetAuditLog(identifier, selectedRole, resetBy);

                    break;

                case "Patient":
                    // Update password for patient account
                    Patient patient = _patientTDG.FetchPatientByIdentifier(encryptedIdentifier);
                    patient.Password = hashedNewPassword;
                    emailAddress = patient.EmailAddress;
                    _patientTDG.UpdatePatient(patient);

                    // Insert audit log once password reset
                    CreateAccountPasswordResetAuditLog(identifier, selectedRole, resetBy);

                    break;

                case "PatientCaregiver":
                    // Update password for patient caregiver account
                    PatientCaregiver patientCaregiver = _patientCaregiverTDG.FetchPatientCaregiverByIdentifier(encryptedIdentifier);
                    patientCaregiver.Password = hashedNewPassword;
                    emailAddress = patientCaregiver.EmailAddress;
                    _patientCaregiverTDG.UpdatePatientCaregiver(patientCaregiver);

                    // Insert audit log once password reset
                    CreateAccountPasswordResetAuditLog(identifier, selectedRole, resetBy);

                    break;
            }

            // Send the password to the email address
            if (!string.IsNullOrEmpty(emailAddress))
            {
                Console.WriteLine("Sending to email...");
                Console.WriteLine("New password: " + newPassword);
            }
            else
            {
                Console.WriteLine("Sending to console...");
                Console.WriteLine("New password: " + newPassword);
            }
        }

        public void DeleteAccount(string identifier, string selectedRole, string deletedBy)
        {
            // Encrypt the identifier with the common key to search the database
            string encryptedIdentifier = _security.EncryptAES128(identifier);

            switch (selectedRole)
            {
                case "Administrator":
                    // Delete an administrator account
                    _administratorTDG.DeleteAdministrator(encryptedIdentifier);

                    // Insert audit log once account deleted
                    CreateAccountDeletionAuditLog(identifier, selectedRole, deletedBy);

                    break;

                case "Doctor":
                    // Delete an doctor account
                    _doctorTDG.DeleteDoctor(encryptedIdentifier);

                    // Insert audit log once account deleted
                    CreateAccountDeletionAuditLog(identifier, selectedRole, deletedBy);

                    break;

                case "Nurse":
                    // Delete an nurse account
                    _nurseTDG.DeleteNurse(encryptedIdentifier);

                    // Insert audit log once account deleted
                    CreateAccountDeletionAuditLog(identifier, selectedRole, deletedBy);

                    break;

                case "Patient":
                    // Delete an patient account
                    _patientTDG.DeletePatient(encryptedIdentifier);

                    // Insert audit log once account deleted
                    CreateAccountDeletionAuditLog(identifier, selectedRole, deletedBy);

                    break;

                case "PatientCaregiver":
                    // Delete an patient caregiver account
                    _patientCaregiverTDG.DeletePatientCaregiver(encryptedIdentifier);

                    // Insert audit log once account deleted
                    CreateAccountDeletionAuditLog(identifier, selectedRole, deletedBy);

                    break;
            }
        }

        public List<Audit> RetrieveAllAuditLogsByTimestamp()
        {
            // Retrieve all audit logs from the database
            List<Audit> auditLogs = _auditAdmin.RetrieveAllAuditLogs();

            // Reverse the list to get the latest one first
            auditLogs.Reverse();

            return auditLogs;
        }

        private void CreateAccountPasswordResetAuditLog(string accountAffectedIdentifier, string accountAffectedRole, string actionBy)
        {
            // Define the account reset audit log parameters
            var actionType = "Critical";
            var actionPerformed = "Account Password Reset";
            var actionDescription = accountAffectedIdentifier + " (" + accountAffectedRole + ") " + "'s password has been reset";
            var actionTimestamp = DateTime.Now.ToString();

            // Create the account reset audit log in the database
            _audit.CreateAuditLog(actionType, actionPerformed, actionDescription, actionTimestamp, actionBy);
        }

        private void CreateAccountDeletionAuditLog(string accountAffectedIdentifier, string accountAffectedRole, string actionBy)
        {
            // Define the account deletion audit log parameters
            var actionType = "Critical";
            var actionPerformed = "Account Deletion";
            var actionDescription = accountAffectedIdentifier + " (" + accountAffectedRole + ") " + "has been deleted";
            var actionTimestamp = DateTime.Now.ToString();
            var encryptedActionBy = actionBy;

            // Create the account deletion audit log in the database
            _audit.CreateAuditLog(actionType, actionPerformed, actionDescription, actionTimestamp, encryptedActionBy);
        }
    }
}
