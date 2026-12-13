namespace DomainLayer.Entity;

public class Administrator : Account
{
    private long administratorId;

    // Getters and Setters
    public long AdministratorId
    {
        get { return administratorId; }
        set { administratorId = value; }
    }

    public Dictionary<string, object> GetAdministratorDetails()
    {
        Dictionary<string, object> administratorDetails = new()
        {
            { "AdministratorId", AdministratorId },
            { "Identifier", Identifier },
            { "Password", Password },
            { "FullName", FullName },
            { "Nationality", Nationality },
            { "IdentityNumber", IdentityNumber },
            { "PhoneNumber", PhoneNumber },
            { "EmailAddress", EmailAddress },
            { "PreferredNotificationPlatform", PreferredNotificationPlatform }
        };

        return administratorDetails;
    }

    public void SetAdministratorDetails(string identifier, string password, string fullName, string nationality, string identityNumber, string phoneNumber, string emailAddress, string preferredNotificationPlatform)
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
        return "Administrator";
    }
}
