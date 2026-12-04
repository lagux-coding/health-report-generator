namespace CDMEDTECH.api.Domain.Entities;

/// <summary>
/// Stores a single biomarker measurement with both raw source values and normalized standard value.
/// </summary>
public class LabMeasurement
{
    public Guid Id { get; set; }
    public Guid LabRecordId { get; set; }
    public string BiomarkerCode { get; set; } = string.Empty;
    public string? RawValue { get; set; }
    public string? RawUnit { get; set; }
    public double? StandardValue { get; set; }

    public LabRecord LabRecord { get; set; } = null!;
}
