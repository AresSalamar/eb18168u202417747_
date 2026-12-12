namespace Repsol.ServiceStations.u202417747.Shared.Domain.Model;

public abstract class AuditableEntity
{
    public int Id { get; protected set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public void SetAudit(bool created)
    {
        var now = DateTime.UtcNow;
        if (created) CreatedAt = now;
        UpdatedAt = now;
    }
}
