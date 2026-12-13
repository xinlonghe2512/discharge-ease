namespace DomainLayer.Entity;

public class Patient : Account
{
    private long patientId;

    // Getters and Setters
    public long PatientId
    {
        get { return patientId; }
        set { patientId = value; }
    }

    public Dictionary<string, object> GetPatientDetails()
    {
        Dictionary<string, object> patientDetails = new()
        {
            { "PatientId", PatientId },
            { "Identifier", Identifier },
            { "Password", Password },
            { "FullName", FullName },
            { "Nationality", Nationality },
            { "IdentityNumber", IdentityNumber },
            { "PhoneNumber", PhoneNumber },
            { "EmailAddress", EmailAddress },
            { "PreferredNotificationPlatform", PreferredNotificationPlatform },
        };

        return patientDetails;
    }

    public void SetPatientDetails(string identifier, string password, string fullName, string nationality, string identityNumber, string phoneNumber, string emailAddress, string preferredNotificationPlatform)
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
        return "Patient";
    }
}
