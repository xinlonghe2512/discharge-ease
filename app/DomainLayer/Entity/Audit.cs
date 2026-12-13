namespace DomainLayer.Entity;

public class Audit
{
    private long actionId;

    private string actionType = null!;

    private string actionPerformed = null!;

    private string actionDescription = null!;

    private string actionTimestamp = null!;

    private string actionBy = null!;

    // Getters and Setters
    public long ActionId
    {
        get { return actionId; }
        set { actionId = value; }
    }

    public string ActionType
    {
        get { return actionType; }
        set { actionType = value; }
    }

    public string ActionPerformed
    {
        get { return actionPerformed; }
        set { actionPerformed = value; }
    }

    public string ActionDescription
    {
        get { return actionDescription; }
        set { actionDescription = value; }
    }

    public string ActionTimestamp
    {
        get { return actionTimestamp; }
        set { actionTimestamp = value; }
    }

    public string ActionBy
    {
        get { return actionBy; }
        set { actionBy = value; }
    }

    public Dictionary<string, object> GetAuditDetails()
    {
        Dictionary<string, object> auditDetails = new()
        {
            { "ActionId", ActionId },
            { "ActionType", ActionType },
            { "ActionPerformed", ActionPerformed },
            { "ActionDescription", ActionDescription },
            { "ActionTimestamp", ActionTimestamp },
            { "ActionBy", ActionBy },
        };

        return auditDetails;
    }

    public void SetAuditDetails(string actionType, string actionPerformed, string actionDescription, string actionTimestamp, string actionBy)
    {
        ActionType = actionType;
        ActionPerformed = actionPerformed;
        ActionDescription = actionDescription;
        ActionTimestamp = actionTimestamp;
        ActionBy = actionBy;
    }
}
