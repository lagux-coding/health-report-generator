using CTMEDTECH.api.Domain.Enums;

namespace CTMEDTECH.api.Domain.Entities;

/// <summary>
/// Stores an atomic missing-field or validation issue for a lab record.
/// </summary>
public class LabRecordIssue
{
    public Guid Id { get; set; }
    public Guid LabRecordId { get; set; }
    public IssueType IssueType { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string? RawValue { get; set; }
    public string Message { get; set; } = string.Empty;

    public LabRecord LabRecord { get; set; } = null!;
}
