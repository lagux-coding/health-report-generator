using CTMEDTECH.api.Domain.Enums;

namespace CTMEDTECH.api.Domain.Entities;

/// <summary>
/// Represents one imported CSV row and its raw demographic snapshot, status, and computed ages.
/// </summary>
public class LabRecord
{
    public Guid Id { get; set; }
    public Guid ImportBatchId { get; set; }
    public Guid? ClientId { get; set; }
    public int RowNumber { get; set; }

    public string? ClientCodeRaw { get; set; }
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? SexRaw { get; set; }
    public string? DobRaw { get; set; }
    public DateOnly? Dob { get; set; }
    public string? SampleDateRaw { get; set; }
    public DateOnly? SampleDate { get; set; }

    public RecordStatus Status { get; set; }
    public double? ChronologicalAge { get; set; }
    public double? BiologicalAge { get; set; }
    public bool IsDoctorApproved { get; set; }
    public DateTime? DoctorApprovedAtUtc { get; set; }

    public ImportBatch ImportBatch { get; set; } = null!;
    public Client? Client { get; set; }
    public ICollection<LabMeasurement> Measurements { get; set; } = new List<LabMeasurement>();
    public ICollection<LabRecordIssue> Issues { get; set; } = new List<LabRecordIssue>();
}
