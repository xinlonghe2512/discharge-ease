namespace DomainLayer.Entity;

public class PatientCaregiver : Account
{
    private long patientCaregiverId;

    // Getters and Setters
    public long PatientCaregiverId
    {
        get { return patientCaregiverId; }
        set { patientCaregiverId = value; }
    }

    public Dictionary<string, object> GetPatientCaregiverDetails()
    {
        Dictionary<string, object> patientCaregiverDetails = new()
        {
            { "PatientCaregiverId", PatientCaregiverId },
            { "Identifier", Identifier },
            { "Password", Password },
            { "FullName", FullName },
            { "Nationality", Nationality },
            { "IdentityNumber", IdentityNumber },
            { "PhoneNumber", PhoneNumber },
            { "EmailAddress", EmailAddress },
            { "PreferredNotificationPlatform", PreferredNotificationPlatform },
        };

        return patientCaregiverDetails;
    }

    public void SetPatientCaregiverDetails(string identifier, string password, string fullName, string nationality, string identityNumber, string phoneNumber, string emailAddress, string preferredNotificationPlatform)
    {
        Identifier = identifier;
        Password = password;
        FullName = fullName;
        Nationality = nationality;
        IdentityNumber = identityNumber;
        PhoneNumber = phoneNumber;
        EmailAddress = emailAddress;
        PreferredNotificationPlatform = preferredNotificationPlatform;
    }

    public override string GetAccountType()
    {
        return "PatientCaregiver";
    }
}
