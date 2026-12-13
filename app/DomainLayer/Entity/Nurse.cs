namespace DomainLayer.Entity;

public class Nurse : Account
{
    private long nurseId;

    public string preferredService = "NIL";

    // Getters and Setters
    public long NurseId
    {
        get { return nurseId; }
        set { nurseId = value; }
    }

    public string PreferredService
    {
        get { return preferredService; }
        set { preferredService = value; }
    }

    public Dictionary<string, object> GetNurseDetails()
    {
        Dictionary<string, object> nurseDetails = new()
        {
            { "NurseId", NurseId },
            { "Identifier", Identifier },
            { "Password", Password },
            { "FullName", FullName },
            { "Nationality", Nationality },
            { "IdentityNumber", IdentityNumber },
            { "PhoneNumber", PhoneNumber },
            { "EmailAddress", EmailAddress },
            { "PreferredNotificationPlatform", PreferredNotificationPlatform },
            { "PreferredService", PreferredService }
        };

        return nurseDetails;
    }

    public void SetNurseDetails(string identifier, string password, string fullName, string nationality, string identityNumber, string phoneNumber, string emailAddress, string preferredNotificationPlatform)
    {
        Identifier = identifier;
        Password = password;
        FullName = fullName;
        Nationality = nationality;
        IdentityNumber = identityNumber;
        PhoneNumber = phoneNumber;
        EmailAddress = emailAddress;
        PreferredNotificationPlatform = preferredNotificationPlatform;
        PreferredService = preferredService;
    }

    public override string GetAccountType()
    {
        return "Nurse";
    }
}
