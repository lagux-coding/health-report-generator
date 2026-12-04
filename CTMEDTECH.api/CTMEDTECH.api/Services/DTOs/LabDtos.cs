using CTMEDTECH.api.Domain.Enums;

namespace CTMEDTECH.api.Services.DTOs;

public sealed record ClientListItemDto(
    string ClientCode,
    string? SampleDate,
    RecordStatus Status,
    string StatusLabel,
    IReadOnlyList<string> Reasons,
    IReadOnlyList<int> RowNumbers);

public sealed record ImportBatchResultDto(
    Guid BatchId,
    string FileName,
    DateTime ImportedAtUtc,
    int TotalRows,
    int ReadyCount,
    int MissingDataCount,
    int NeedsReviewCount,
    IReadOnlyList<ClientListItemDto> Clients);

public sealed record BiomarkerReportItemDto(
    string Code,
    string Name,
    double Value,
    string Unit,
    string Explanation,
    bool IsFlagged);

public sealed record DoctorFlagDto(
    string MarkerCode,
    string Message);

public sealed record ClientReportDto(
    string ClientCode,
    string FullName,
    string SampleDate,
    double ChronologicalAge,
    double BiologicalAge,
    double AgeDifference,
    IReadOnlyList<BiomarkerReportItemDto> Markers,
    IReadOnlyList<DoctorFlagDto> DoctorFlags,
    string Disclaimer);
