namespace DomainLayer.Entity;

public class Doctor : Account
{
    private long doctorId;

    // Getters and Setters
    public long DoctorId
    {
        get { return doctorId; }
        set { doctorId = value; }
    }

    public Dictionary<string, object> GetDoctorDetails()
    {
        Dictionary<string, object> doctorAccountDetails = new()
        {
            { "DoctorId", DoctorId },
            { "Identifier", Identifier },
            { "Password", Password },
            { "FullName", FullName },
            { "Nationality", Nationality },
            { "IdentityNumber", IdentityNumber },
            { "PhoneNumber", PhoneNumber },
            { "EmailAddress", EmailAddress },
            { "PreferredNotificationPlatform", PreferredNotificationPlatform }
        };

        return doctorAccountDetails;
    }

    public void SetDoctorDetails(string identifier, string password, string fullName, string nationality, string identityNumber, string phoneNumber, string emailAddress, string preferredNotificationPlatform)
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
        return "Doctor";
    }
}
