using DomainLayer.Entity;
using DomainLayer.Interface;
using DomainLayer.InterfaceToOthers;

namespace DomainLayer.Control;

public class AccountFactory
{
    private readonly IAdministratorTDG _administratorTDG;
    private readonly IDoctorTDG _doctorTDG;
    private readonly INurseTDG _nurseTDG;
    private readonly IPatientTDG _patientTDG;
    private readonly IPatientCaregiverTDG _patientCaregiverTDG;
    private readonly ISecurity _security;

    public AccountFactory(IAdministratorTDG administratorTDG, IDoctorTDG doctorTDG, INurseTDG nurseTDG, IPatientTDG patientTDG, IPatientCaregiverTDG patientCaregiverTDG, ISecurity security)
    {
        _administratorTDG = administratorTDG;
        _patientTDG = patientTDG;
        _doctorTDG = doctorTDG;
        _nurseTDG = nurseTDG;
        _patientTDG = patientTDG;
        _patientCaregiverTDG = patientCaregiverTDG;
        _security = security;
    }

    public Account MakeAccount(string accountType, params object[] args)
    {
        // Encrypt the given common account properties with the common key to search the database
        // The given password is hashed instead of encrypted
        var identifier = _security.EncryptAES128((string)args[0]);
        var hashedPassword = _security.ComputeSHA256Hash((string)args[1]);
        var fullName = _security.EncryptAES128((string)args[2]);
        var nationality = _security.EncryptAES128((string)args[3]);
        var identityNumber = _security.EncryptAES128((string)args[4]);
        var phoneNumber = _security.EncryptAES128((string)args[5]);
        var emailAddress = _security.EncryptAES128((string)args[6]);
        var preferredNotificationPlatform =_security.EncryptAES128((string)args[7]);

        // Create the new user based on the role in the database
        switch (accountType)
        {
            case "Administrator":
                var newAdministrator = new Administrator();
                newAdministrator.SetAdministratorDetails(identifier, hashedPassword, fullName, nationality, identityNumber, phoneNumber, emailAddress, preferredNotificationPlatform);
                _administratorTDG.AddAdministrator(newAdministrator);
                return newAdministrator;

            case "Doctor":
                var doctor = new Doctor();
                doctor.SetDoctorDetails(identifier, hashedPassword, fullName, nationality, identityNumber, phoneNumber, emailAddress, preferredNotificationPlatform);
                _doctorTDG.AddDoctor(doctor);
                return doctor;

            case "Nurse":
                var newNurse = new Nurse();
                newNurse.SetNurseDetails(identifier, hashedPassword, fullName, nationality, identityNumber, phoneNumber, emailAddress, preferredNotificationPlatform);
                _nurseTDG.AddNurse(newNurse);
                return newNurse;

            case "Patient":
                var patient = new Patient();
                patient.SetPatientDetails(identifier, hashedPassword, fullName, nationality, identityNumber, phoneNumber, emailAddress, preferredNotificationPlatform);
                _patientTDG.AddPatient(patient);
                return patient;

            case "PatientCaregiver":
                var newPatientCaregiver = new PatientCaregiver();
                newPatientCaregiver.SetPatientCaregiverDetails(identifier, hashedPassword, fullName, nationality, identityNumber, phoneNumber, emailAddress, preferredNotificationPlatform);
                _patientCaregiverTDG.AddPatientCaregiver(newPatientCaregiver);
                return newPatientCaregiver;

            default:
                throw new ArgumentException("Invalid user type"); ;
        }
    }
}
