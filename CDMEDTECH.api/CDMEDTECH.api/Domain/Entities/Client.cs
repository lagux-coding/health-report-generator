namespace CDMEDTECH.api.Domain.Entities;

/// <summary>
/// Canonical client identity keyed by client code.
/// </summary>
public class Client
{
    public Guid Id { get; set; }
    public string ClientCode { get; set; } = string.Empty;

    public ICollection<LabRecord> Records { get; set; } = new List<LabRecord>();
}
