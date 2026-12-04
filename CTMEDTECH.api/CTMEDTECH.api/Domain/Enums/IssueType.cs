namespace CTMEDTECH.api.Domain.Enums;

/// <summary>
/// Atomic issue category recorded during CSV import and validation.
/// </summary>
public enum IssueType
{
    MissingValue,
    InvalidDate,
    InvalidNumber,
    UnsupportedUnit,
    OutOfRange,
    DuplicateConflict,
    InvalidRow
}
