namespace DomainLayer.Entity;

public abstract class Account
{
    private string identifier = null!;

    private string password = null!;

    private string fullName = null!;

    private string nationality = null!;

    private string identityNumber = null!;

    private string phoneNumber = null!;

    private string emailAddress = null!;

    private string preferredNotificationPlatform = null!;

    // Getters and Setters
    public string Identifier
    {
        get { return identifier; }
        set { identifier = value; }
    }

    public string Password
    {
        get { return password; }
        set { password = value; }
    }

    public string FullName
    {
        get { return fullName; }
        set { fullName = value; }
    }

    public string Nationality
    {
        get { return nationality; }
        set { nationality = value; }
    }

    public string IdentityNumber
    {
        get { return identityNumber; }
        set { identityNumber = value; }
    }

    public string PhoneNumber
    {
        get { return phoneNumber; }
        set { phoneNumber = value; }
    }
    public string PreferredNotificationPlatform
    {
        get { return preferredNotificationPlatform; }
        set { preferredNotificationPlatform = value; }
    }

    public string EmailAddress
    {
        get { return emailAddress; }
        set { emailAddress = value; }
    }

    public abstract string GetAccountType();

    public Dictionary<string, object> GetAccountDetails()
    {
        Dictionary<string, object> accountDetails = new()
        {
            { "Identifier", Identifier },
            { "Password", Password },
            { "FullName", FullName },
            { "Nationality", Nationality },
            { "IdentityNumber", IdentityNumber },
            { "PhoneNumber", PhoneNumber },
            { "EmailAddress", EmailAddress },
            { "PreferredNotificationPlatform", PreferredNotificationPlatform }
        };

        return accountDetails;
    }
}
