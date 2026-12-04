namespace CDMEDTECH.api.Domain.Entities;

/// <summary>
/// Represents a single CSV file upload batch.
/// </summary>
public class ImportBatch
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DateTime ImportedAtUtc { get; set; }
    public int TotalRows { get; set; }

    public ICollection<LabRecord> Records { get; set; } = new List<LabRecord>();
}
