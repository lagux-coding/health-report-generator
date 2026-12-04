using CTMEDTECH.api.Services.DTOs;

namespace CTMEDTECH.api.Services.Interfaces;

public interface ILabBatchService
{
    Task<ImportBatchResultDto> ImportCsvAsync(
        string fileName,
        Stream csvStream,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ClientListItemDto>> GetLatestClientsAsync(
        CancellationToken cancellationToken = default);

    Task<DoctorReviewDto?> GetDoctorReviewAsync(
        string clientCode,
        DateOnly? sampleDate = null,
        CancellationToken cancellationToken = default);

    Task<ApprovalResultDto?> ApproveClientAsync(
        string clientCode,
        DateOnly? sampleDate = null,
        CancellationToken cancellationToken = default);

    Task<ClientReportDto?> GetClientReportAsync(
        string clientCode,
        DateOnly? sampleDate = null,
        CancellationToken cancellationToken = default);
}
