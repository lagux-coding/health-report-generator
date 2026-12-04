using System.Globalization;
using AutoMapper;
using CTMEDTECH.api.Domain.Entities;
using CTMEDTECH.api.Domain.Enums;
using CTMEDTECH.api.Domain.Services;
using CTMEDTECH.api.Repositories.Interfaces;
using CTMEDTECH.api.Services.DTOs;
using CTMEDTECH.api.Services.Interfaces;

namespace CTMEDTECH.api.Services;

/// <summary>
/// Application service orchestrating CSV import, persistence via Unit of Work, doctor review, and report generation.
/// Never logs client full names or phone numbers (Section 4.6).
/// </summary>
public class LabBatchService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ILogger<LabBatchService> logger) : ILabBatchService
{
    private const string ReportDisclaimer =
        "Lưu ý: Báo cáo này chỉ mang tính thông tin tham khảo về tuổi sinh học ước tính từ xét nghiệm máu, không phải chẩn đoán y khoa và không thay thế tư vấn trực tiếp của bác sĩ.";

    public async Task<ImportBatchResultDto> ImportCsvAsync(
        string fileName,
        Stream csvStream,
        CancellationToken cancellationToken = default)
    {
        var parsedRows = CsvLabParser.Parse(csvStream);
        if (parsedRows.Count == 0)
        {
            throw new FormatException("Tệp CSV không có dòng dữ liệu nào.");
        }

        var processedRecords = LabBatchProcessor.Process(parsedRows);

        var batch = new ImportBatch
        {
            Id = Guid.NewGuid(),
            FileName = Path.GetFileName(fileName),
            ImportedAtUtc = DateTime.UtcNow,
            TotalRows = processedRecords.Count
        };

        var distinctCodes = processedRecords
            .Where(r => !string.IsNullOrWhiteSpace(r.NormalizedClientCode))
            .Select(r => r.NormalizedClientCode!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var existingClients = await unitOfWork.Clients.GetByCodesAsync(distinctCodes, cancellationToken);
            var clientLookup = new Dictionary<string, Client>(existingClients, StringComparer.OrdinalIgnoreCase);
            var newClients = new List<Client>();

            foreach (var code in distinctCodes)
            {
                if (!clientLookup.ContainsKey(code))
                {
                    var created = new Client
                    {
                        Id = Guid.NewGuid(),
                        ClientCode = code
                    };
                    clientLookup[code] = created;
                    newClients.Add(created);
                }
            }

            if (newClients.Count > 0)
            {
                await unitOfWork.Clients.AddRangeAsync(newClients, cancellationToken);
            }

            foreach (var p in processedRecords)
            {
                Guid? clientId = p.NormalizedClientCode is not null && clientLookup.TryGetValue(p.NormalizedClientCode, out var c)
                    ? c.Id
                    : null;

                var record = mapper.Map<LabRecord>(p);
                record.Id = Guid.NewGuid();
                record.ImportBatchId = batch.Id;
                record.ClientId = clientId;

                foreach (var m in record.Measurements)
                {
                    m.Id = Guid.NewGuid();
                    m.LabRecordId = record.Id;
                }

                foreach (var issue in record.Issues)
                {
                    issue.Id = Guid.NewGuid();
                    issue.LabRecordId = record.Id;
                }

                batch.Records.Add(record);
            }

            await unitOfWork.Batches.AddAsync(batch, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }, cancellationToken);

        var clients = BuildClientList(batch.Records);
        logger.LogInformation(
            "Imported lab batch {BatchId} with {TotalRows} rows (Ready={Ready}, MissingData={Missing}, NeedsReview={Review}).",
            batch.Id,
            batch.TotalRows,
            clients.Count(c => c.Status == RecordStatus.Ready),
            clients.Count(c => c.Status == RecordStatus.MissingData),
            clients.Count(c => c.Status == RecordStatus.NeedsReview));

        return new ImportBatchResultDto(
            BatchId: batch.Id,
            FileName: batch.FileName,
            ImportedAtUtc: batch.ImportedAtUtc,
            TotalRows: batch.TotalRows,
            ReadyCount: clients.Count(c => c.Status == RecordStatus.Ready),
            MissingDataCount: clients.Count(c => c.Status == RecordStatus.MissingData),
            NeedsReviewCount: clients.Count(c => c.Status == RecordStatus.NeedsReview),
            Clients: clients);
    }

    public async Task<IReadOnlyList<ClientListItemDto>> GetLatestClientsAsync(
        CancellationToken cancellationToken = default)
    {
        var latestBatch = await unitOfWork.Batches.GetLatestBatchAsync(cancellationToken);
        if (latestBatch is null)
        {
            return [];
        }

        return BuildClientList(latestBatch.Records);
    }

    public async Task<DoctorReviewDto?> GetDoctorReviewAsync(
        string clientCode,
        DateOnly? sampleDate = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(clientCode))
        {
            return null;
        }

        var record = await unitOfWork.Batches.GetLatestRecordByClientCodeAsync(
            clientCode,
            sampleDate,
            trackChanges: false,
            cancellationToken);

        if (record is null)
        {
            return null;
        }

        var measurementMap = record.Measurements.ToDictionary(
            m => m.BiomarkerCode,
            StringComparer.OrdinalIgnoreCase);

        var flags = EvaluateFlagsFromMeasurements(record.Status, measurementMap);
        var flaggedCodes = flags.Select(f => f.MarkerCode).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var measurementItems = BiomarkerCatalog.All.Select(def =>
        {
            measurementMap.TryGetValue(def.Code, out var m);
            return new DoctorMeasurementItemDto(
                Code: def.Code,
                Name: def.DisplayName,
                RawValue: m?.RawValue,
                RawUnit: m?.RawUnit ?? (def.HasUnitColumn ? null : def.StandardUnit),
                StandardValue: m?.StandardValue is { } v ? Math.Round(v, 2, MidpointRounding.AwayFromZero) : null,
                StandardUnit: def.StandardUnit,
                IsFlagged: flaggedCodes.Contains(def.Code));
        }).ToList();

        return new DoctorReviewDto(
            ClientCode: record.Client?.ClientCode ?? record.ClientCodeRaw ?? clientCode,
            FullName: record.FullName ?? string.Empty,
            Dob: record.Dob?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? record.DobRaw,
            Sex: record.SexRaw,
            SampleDate: record.SampleDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? record.SampleDateRaw,
            Status: record.Status,
            StatusLabel: ToStatusLabel(record.Status),
            ChronologicalAge: record.ChronologicalAge.HasValue
                ? PhenoAgeCalculator.RoundForDisplay(record.ChronologicalAge.Value, 2)
                : null,
            BiologicalAge: record.BiologicalAge.HasValue
                ? PhenoAgeCalculator.RoundForDisplay(record.BiologicalAge.Value, 1)
                : null,
            IsDoctorApproved: record.IsDoctorApproved,
            DoctorApprovedAtUtc: record.DoctorApprovedAtUtc,
            Measurements: measurementItems,
            DoctorFlags: mapper.Map<List<DoctorFlagDto>>(flags),
            Issues: record.Issues.Select(i => i.Message).Distinct(StringComparer.Ordinal).ToList());
    }

    public async Task<ApprovalResultDto?> ApproveClientAsync(
        string clientCode,
        DateOnly? sampleDate = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(clientCode))
        {
            return null;
        }

        var record = await unitOfWork.Batches.GetLatestRecordByClientCodeAsync(
            clientCode,
            sampleDate,
            trackChanges: true,
            cancellationToken);

        if (record is null)
        {
            return null;
        }

        if (record.Status != RecordStatus.Ready || !record.SampleDate.HasValue)
        {
            throw new InvalidOperationException(
                $"Hồ sơ '{record.Client?.ClientCode ?? clientCode}' đang ở trạng thái '{ToStatusLabel(record.Status)}', không thể duyệt để in báo cáo.");
        }

        if (!record.IsDoctorApproved)
        {
            record.IsDoctorApproved = true;
            record.DoctorApprovedAtUtc = DateTime.UtcNow;
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "Doctor approved record for client {ClientCode} on sample date {SampleDate}.",
                record.Client?.ClientCode ?? clientCode,
                record.SampleDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        return new ApprovalResultDto(
            ClientCode: record.Client?.ClientCode ?? clientCode,
            SampleDate: record.SampleDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            IsDoctorApproved: record.IsDoctorApproved,
            DoctorApprovedAtUtc: record.DoctorApprovedAtUtc ?? DateTime.UtcNow);
    }

    public async Task<ClientReportDto?> GetClientReportAsync(
        string clientCode,
        DateOnly? sampleDate = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(clientCode))
        {
            return null;
        }

        var record = await unitOfWork.Batches.GetLatestRecordByClientCodeAsync(
            clientCode,
            sampleDate,
            trackChanges: false,
            cancellationToken);

        if (record is null)
        {
            return null;
        }

        if (record.Status != RecordStatus.Ready ||
            !record.ChronologicalAge.HasValue ||
            !record.BiologicalAge.HasValue ||
            !record.SampleDate.HasValue)
        {
            throw new InvalidOperationException(
                $"Hồ sơ '{record.Client?.ClientCode ?? clientCode}' đang ở trạng thái '{ToStatusLabel(record.Status)}', không thể xuất báo cáo.");
        }

        if (!record.IsDoctorApproved)
        {
            throw new InvalidOperationException(
                "Hồ sơ chưa được bác sĩ duyệt. Vui lòng xem và bấm \"Duyệt\" tại màn hình bác sĩ trước khi in báo cáo.");
        }

        var stdValues = record.Measurements.ToDictionary(
            m => m.BiomarkerCode,
            m => m.StandardValue ?? 0.0,
            StringComparer.OrdinalIgnoreCase);

        var flags = DoctorFlagEvaluator.Evaluate(
            albuminGL: stdValues[BiomarkerCatalog.Albumin],
            glucoseMmolL: stdValues[BiomarkerCatalog.Glucose],
            crpMgL: stdValues[BiomarkerCatalog.Crp],
            rdwPct: stdValues[BiomarkerCatalog.RdwPct]);

        var flaggedCodes = flags.Select(f => f.MarkerCode).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var markers = BiomarkerCatalog.All
            .Select(def => new BiomarkerReportItemDto(
                Code: def.Code,
                Name: def.DisplayName,
                Value: Math.Round(stdValues[def.Code], 2, MidpointRounding.AwayFromZero),
                Unit: def.StandardUnit,
                Explanation: def.ClientExplanation,
                IsFlagged: flaggedCodes.Contains(def.Code)))
            .ToList();

        var chronoAge = record.ChronologicalAge.Value;
        var bioAge = record.BiologicalAge.Value;

        return new ClientReportDto(
            ClientCode: record.Client?.ClientCode ?? record.ClientCodeRaw ?? clientCode,
            FullName: record.FullName ?? string.Empty,
            SampleDate: record.SampleDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ChronologicalAge: PhenoAgeCalculator.RoundForDisplay(chronoAge, 2),
            BiologicalAge: PhenoAgeCalculator.RoundForDisplay(bioAge, 1),
            AgeDifference: PhenoAgeCalculator.RoundForDisplay(bioAge - chronoAge, 1),
            Markers: markers,
            DoctorFlags: mapper.Map<List<DoctorFlagDto>>(flags),
            Disclaimer: ReportDisclaimer);
    }

    private static IReadOnlyList<DoctorFlag> EvaluateFlagsFromMeasurements(
        RecordStatus status,
        IReadOnlyDictionary<string, LabMeasurement> measurementMap)
    {
        if (status != RecordStatus.Ready)
        {
            return [];
        }

        return DoctorFlagEvaluator.Evaluate(
            albuminGL: measurementMap[BiomarkerCatalog.Albumin].StandardValue ?? 0.0,
            glucoseMmolL: measurementMap[BiomarkerCatalog.Glucose].StandardValue ?? 0.0,
            crpMgL: measurementMap[BiomarkerCatalog.Crp].StandardValue ?? 0.0,
            rdwPct: measurementMap[BiomarkerCatalog.RdwPct].StandardValue ?? 0.0);
    }

    private static IReadOnlyList<ClientListItemDto> BuildClientList(IEnumerable<LabRecord> records)
    {
        var grouped = records
            .OrderBy(r => r.RowNumber)
            .GroupBy(r =>
            {
                var code = r.Client?.ClientCode ?? r.ClientCodeRaw?.Trim();
                if (string.IsNullOrWhiteSpace(code))
                {
                    return $"__ROW_{r.RowNumber}";
                }

                var dateKey = r.SampleDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                    ?? r.SampleDateRaw?.Trim()
                    ?? string.Empty;
                return $"{code.ToUpperInvariant()}::{dateKey}";
            });

        var list = new List<ClientListItemDto>();
        foreach (var group in grouped)
        {
            var items = group.ToList();
            var first = items[0];
            var clientCode = first.Client?.ClientCode ?? first.ClientCodeRaw?.Trim() ?? $"(Dòng {first.RowNumber} thiếu mã)";
            var sampleDate = first.SampleDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? first.SampleDateRaw;

            var status = items.Any(r => r.Status == RecordStatus.NeedsReview)
                ? RecordStatus.NeedsReview
                : items.Any(r => r.Status == RecordStatus.MissingData)
                    ? RecordStatus.MissingData
                    : RecordStatus.Ready;

            var isApproved = status == RecordStatus.Ready && items.All(r => r.IsDoctorApproved);
            var approvedAt = isApproved ? items.Max(r => r.DoctorApprovedAtUtc) : null;

            var reasons = items
                .SelectMany(r => r.Issues)
                .Select(i => i.Message)
                .Distinct(StringComparer.Ordinal)
                .ToList();

            list.Add(new ClientListItemDto(
                ClientCode: clientCode,
                SampleDate: sampleDate,
                Status: status,
                StatusLabel: ToStatusLabel(status),
                IsDoctorApproved: isApproved,
                DoctorApprovedAtUtc: approvedAt,
                Reasons: reasons,
                RowNumbers: items.Select(r => r.RowNumber).ToList()));
        }

        return list;
    }

    private static string ToStatusLabel(RecordStatus status) => status switch
    {
        RecordStatus.Ready => "Sẵn sàng",
        RecordStatus.MissingData => "Thiếu dữ liệu",
        RecordStatus.NeedsReview => "Cần kiểm tra lại",
        _ => "Không xác định"
    };
}
