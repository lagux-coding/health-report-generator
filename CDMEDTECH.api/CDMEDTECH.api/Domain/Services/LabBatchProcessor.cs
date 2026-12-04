using System.Globalization;
using CDMEDTECH.api.Domain.Enums;

namespace CDMEDTECH.api.Domain.Services;

public sealed record ProcessedMeasurement(
    string BiomarkerCode,
    string? RawValue,
    string? RawUnit,
    double? StandardValue);

public sealed record ProcessedIssue(
    IssueType IssueType,
    string FieldName,
    string? RawValue,
    string Message);

public sealed class ProcessedLabRecord
{
    public int RowNumber { get; init; }
    public string? ClientCodeRaw { get; init; }
    public string? NormalizedClientCode { get; init; }
    public string? FullName { get; init; }
    public string? Phone { get; init; }
    public string? SexRaw { get; init; }
    public string? DobRaw { get; init; }
    public DateOnly? Dob { get; init; }
    public string? SampleDateRaw { get; init; }
    public DateOnly? SampleDate { get; init; }
    public RecordStatus Status { get; set; }
    public double? ChronologicalAge { get; set; }
    public double? BiologicalAge { get; set; }
    public List<ProcessedMeasurement> Measurements { get; } = [];
    public List<ProcessedIssue> Issues { get; } = [];
}

/// <summary>
/// Validates, normalizes, detects same-day duplicates, classifies status, and computes biological age
/// strictly following Sections 4.1–4.4 without fabricating or modifying raw data.
/// </summary>
public static class LabBatchProcessor
{
    public static IReadOnlyList<ProcessedLabRecord> Process(IReadOnlyList<ParsedLabRow> rows)
    {
        var processed = rows.Select(ProcessSingleRow).ToList();
        FlagSameDayDuplicates(processed);
        FlagCrossDateDemographicConflicts(processed);
        FinalizeStatusesAndAges(processed);
        return processed;
    }

    private static ProcessedLabRecord ProcessSingleRow(ParsedLabRow row)
    {
        var clientCodeNorm = string.IsNullOrWhiteSpace(row.ClientCode)
            ? null
            : row.ClientCode.Trim();

        DateOnly? dob = null;
        DateOnly? sampleDate = null;

        var record = new ProcessedLabRecord
        {
            RowNumber = row.RowNumber,
            ClientCodeRaw = row.ClientCode,
            NormalizedClientCode = clientCodeNorm,
            FullName = row.FullName,
            Phone = row.Phone,
            SexRaw = row.Sex,
            DobRaw = row.Dob,
            SampleDateRaw = row.SampleDate
        };

        if (row.IsMalformedRow)
        {
            record.Issues.Add(new ProcessedIssue(
                IssueType.InvalidRow,
                "csv_row",
                null,
                row.MalformedMessage ?? $"Dòng {row.RowNumber} sai định dạng CSV."));
            return record;
        }

        if (clientCodeNorm is null)
        {
            record.Issues.Add(new ProcessedIssue(
                IssueType.MissingValue,
                "client_code",
                row.ClientCode,
                "Thiếu mã khách (client_code)."));
        }

        if (string.IsNullOrWhiteSpace(row.FullName))
        {
            record.Issues.Add(new ProcessedIssue(
                IssueType.MissingValue,
                "full_name",
                row.FullName,
                "Thiếu họ tên khách (full_name)."));
        }

        if (string.IsNullOrWhiteSpace(row.Sex))
        {
            record.Issues.Add(new ProcessedIssue(
                IssueType.MissingValue,
                "sex",
                row.Sex,
                "Thiếu giới tính (sex)."));
        }
        else if (!row.Sex.Trim().Equals("F", StringComparison.OrdinalIgnoreCase) &&
                 !row.Sex.Trim().Equals("M", StringComparison.OrdinalIgnoreCase))
        {
            record.Issues.Add(new ProcessedIssue(
                IssueType.InvalidRow,
                "sex",
                row.Sex,
                $"Giới tính '{row.Sex}' không hợp lệ (chỉ chấp nhận F hoặc M)."));
        }

        if (string.IsNullOrWhiteSpace(row.Dob))
        {
            record.Issues.Add(new ProcessedIssue(
                IssueType.MissingValue,
                "dob",
                row.Dob,
                "Thiếu ngày sinh (dob)."));
        }
        else if (DateOnly.TryParseExact(row.Dob.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDob))
        {
            dob = parsedDob;
        }
        else
        {
            record.Issues.Add(new ProcessedIssue(
                IssueType.InvalidDate,
                "dob",
                row.Dob,
                $"Ngày sinh '{row.Dob}' không đúng định dạng YYYY-MM-DD."));
        }

        if (string.IsNullOrWhiteSpace(row.SampleDate))
        {
            record.Issues.Add(new ProcessedIssue(
                IssueType.MissingValue,
                "sample_date",
                row.SampleDate,
                "Thiếu ngày lấy mẫu (sample_date)."));
        }
        else if (DateOnly.TryParseExact(row.SampleDate.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedSampleDate))
        {
            sampleDate = parsedSampleDate;
        }
        else
        {
            record.Issues.Add(new ProcessedIssue(
                IssueType.InvalidDate,
                "sample_date",
                row.SampleDate,
                $"Ngày lấy mẫu '{row.SampleDate}' không đúng định dạng YYYY-MM-DD."));
        }

        if (dob.HasValue && sampleDate.HasValue && sampleDate.Value <= dob.Value)
        {
            record.Issues.Add(new ProcessedIssue(
                IssueType.InvalidDate,
                "sample_date",
                row.SampleDate,
                $"Ngày lấy mẫu ({row.SampleDate}) phải sau ngày sinh ({row.Dob})."));
        }

        var result = new ProcessedLabRecord
        {
            RowNumber = row.RowNumber,
            ClientCodeRaw = row.ClientCode,
            NormalizedClientCode = clientCodeNorm,
            FullName = row.FullName,
            Phone = row.Phone,
            SexRaw = row.Sex,
            DobRaw = row.Dob,
            Dob = dob,
            SampleDateRaw = row.SampleDate,
            SampleDate = sampleDate
        };
        result.Issues.AddRange(record.Issues);

        foreach (var def in BiomarkerCatalog.All)
        {
            row.Biomarkers.TryGetValue(def.Code, out var cell);
            var rawValue = cell.Value;
            var rawUnit = cell.Unit;

            if (string.IsNullOrWhiteSpace(rawValue))
            {
                result.Measurements.Add(new ProcessedMeasurement(def.Code, rawValue, rawUnit, null));
                result.Issues.Add(new ProcessedIssue(
                    IssueType.MissingValue,
                    def.Code,
                    rawValue,
                    $"Thiếu chỉ số {def.DisplayName} ({def.Code})."));
                continue;
            }

            if (!double.TryParse(rawValue.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var numericRaw) ||
                double.IsNaN(numericRaw) ||
                double.IsInfinity(numericRaw))
            {
                result.Measurements.Add(new ProcessedMeasurement(def.Code, rawValue, rawUnit, null));
                result.Issues.Add(new ProcessedIssue(
                    IssueType.InvalidNumber,
                    def.Code,
                    rawValue,
                    $"Giá trị '{rawValue}' của {def.DisplayName} không phải số hợp lệ."));
                continue;
            }

            if (def.HasUnitColumn && string.IsNullOrWhiteSpace(rawUnit))
            {
                result.Measurements.Add(new ProcessedMeasurement(def.Code, rawValue, rawUnit, null));
                result.Issues.Add(new ProcessedIssue(
                    IssueType.MissingValue,
                    $"{def.Code}_unit",
                    rawUnit,
                    $"Thiếu đơn vị cho chỉ số {def.DisplayName}."));
                continue;
            }

            var conversion = UnitConverter.ToStandardUnit(def.Code, numericRaw, rawUnit);
            if (!conversion.IsSuccess)
            {
                result.Measurements.Add(new ProcessedMeasurement(def.Code, rawValue, rawUnit, null));
                result.Issues.Add(new ProcessedIssue(
                    IssueType.UnsupportedUnit,
                    $"{def.Code}_unit",
                    rawUnit,
                    conversion.ErrorMessage!));
                continue;
            }

            var standardVal = conversion.StandardValue;
            result.Measurements.Add(new ProcessedMeasurement(def.Code, rawValue, rawUnit, standardVal));

            if (standardVal < def.MinPlausible || standardVal > def.MaxPlausible)
            {
                result.Issues.Add(new ProcessedIssue(
                    IssueType.OutOfRange,
                    def.Code,
                    rawValue,
                    $"Chỉ số {def.DisplayName} = {standardVal.ToString("0.###", CultureInfo.InvariantCulture)} {def.StandardUnit} nằm ngoài miền hợp lý ({def.MinPlausible}–{def.MaxPlausible} {def.StandardUnit})."));
            }
        }

        return result;
    }

    private static void FlagSameDayDuplicates(List<ProcessedLabRecord> records)
    {
        var groups = records
            .Where(r => !string.IsNullOrWhiteSpace(r.NormalizedClientCode))
            .GroupBy(r => (
                Code: r.NormalizedClientCode!.ToUpperInvariant(),
                DateKey: r.SampleDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? r.SampleDateRaw?.Trim() ?? string.Empty));

        foreach (var group in groups)
        {
            var items = group.ToList();
            if (items.Count <= 1)
            {
                continue;
            }

            var diffs = FindDifferences(items);
            var rowNumbers = string.Join(", ", items.Select(x => $"dòng {x.RowNumber}"));
            var dateLabel = group.Key.DateKey.Length > 0 ? group.Key.DateKey : "(trống ngày)";

            string message;
            string? diffSummary = null;
            if (diffs.Count > 0)
            {
                diffSummary = string.Join("; ", diffs);
                message = $"Trùng mã khách {items[0].NormalizedClientCode} ngày {dateLabel} ({rowNumbers}) với giá trị khác nhau: {diffSummary}.";
            }
            else
            {
                message = $"Trùng lặp hoàn toàn bản ghi của mã khách {items[0].NormalizedClientCode} ngày {dateLabel} ({rowNumbers}), cần kiểm tra lại.";
            }

            foreach (var item in items)
            {
                item.Issues.Add(new ProcessedIssue(
                    IssueType.DuplicateConflict,
                    "duplicate_record",
                    diffSummary,
                    message));
            }
        }
    }

    private static void FlagCrossDateDemographicConflicts(List<ProcessedLabRecord> records)
    {
        var clientGroups = records
            .Where(r => !string.IsNullOrWhiteSpace(r.NormalizedClientCode))
            .GroupBy(r => r.NormalizedClientCode!.ToUpperInvariant());

        foreach (var group in clientGroups)
        {
            var items = group.ToList();
            if (items.Count <= 1)
            {
                continue;
            }

            // Skip groups already sharing only one date (already handled by FlagSameDayDuplicates).
            var distinctDates = items
                .Select(r => r.SampleDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? r.SampleDateRaw?.Trim() ?? string.Empty)
                .Distinct(StringComparer.Ordinal)
                .Count();
            if (distinctDates <= 1)
            {
                continue;
            }

            var conflicts = new List<string>();
            void CheckDemographic(string field, Func<ProcessedLabRecord, string?> selector)
            {
                var distinct = items
                    .Select(r => selector(r)?.Trim() ?? "(trống)")
                    .Distinct(StringComparer.Ordinal)
                    .ToList();
                if (distinct.Count > 1)
                {
                    conflicts.Add($"{field}: {string.Join(" vs ", distinct)}");
                }
            }

            CheckDemographic("full_name", r => r.FullName);
            CheckDemographic("dob", r => r.DobRaw);
            CheckDemographic("sex", r => r.SexRaw);

            if (conflicts.Count == 0)
            {
                continue;
            }

            var detail = string.Join("; ", conflicts);
            var message = $"Cùng mã khách {items[0].NormalizedClientCode} nhưng thông tin cá nhân khác nhau giữa các lần lấy mẫu ({detail}).";
            foreach (var item in items)
            {
                item.Issues.Add(new ProcessedIssue(
                    IssueType.DuplicateConflict,
                    "client_demographics",
                    detail,
                    message));
            }
        }
    }

    private static List<string> FindDifferences(List<ProcessedLabRecord> items)
    {
        var diffs = new List<string>();
        var first = items[0];

        void CheckScalar(string field, Func<ProcessedLabRecord, string?> selector)
        {
            var distinct = items
                .Select(r => selector(r)?.Trim() ?? "(trống)")
                .Distinct(StringComparer.Ordinal)
                .ToList();
            if (distinct.Count > 1)
            {
                diffs.Add($"{field}: {string.Join(" vs ", distinct)}");
            }
        }

        CheckScalar("full_name", r => r.FullName);
        CheckScalar("phone", r => r.Phone);
        CheckScalar("dob", r => r.DobRaw);
        CheckScalar("sex", r => r.SexRaw);

        foreach (var def in BiomarkerCatalog.All)
        {
            var distinct = items
                .Select(r =>
                {
                    var m = r.Measurements.FirstOrDefault(x => x.BiomarkerCode == def.Code);
                    if (m is null) return "(không có)";
                    var v = m.RawValue?.Trim() ?? "(trống)";
                    return def.HasUnitColumn ? $"{v} {m.RawUnit?.Trim() ?? ""}".Trim() : v;
                })
                .Distinct(StringComparer.Ordinal)
                .ToList();

            if (distinct.Count > 1)
            {
                diffs.Add($"{def.Code}: {string.Join(" vs ", distinct)}");
            }
        }

        return diffs;
    }

    private static void FinalizeStatusesAndAges(List<ProcessedLabRecord> records)
    {
        foreach (var record in records)
        {
            if (record.Issues.Any(i => i.IssueType != IssueType.MissingValue))
            {
                record.Status = RecordStatus.NeedsReview;
                record.ChronologicalAge = null;
                record.BiologicalAge = null;
                continue;
            }

            if (record.Issues.Any(i => i.IssueType == IssueType.MissingValue))
            {
                record.Status = RecordStatus.MissingData;
                record.ChronologicalAge = null;
                record.BiologicalAge = null;
                continue;
            }

            var dob = record.Dob!.Value;
            var sampleDate = record.SampleDate!.Value;
            var values = record.Measurements.ToDictionary(m => m.BiomarkerCode, m => m.StandardValue!.Value);

            var age = PhenoAgeCalculator.CalculateChronologicalAge(dob, sampleDate);
            var bioAge = PhenoAgeCalculator.CalculateBiologicalAge(new PhenoAgeInput(
                AlbuminGL: values[BiomarkerCatalog.Albumin],
                CreatinineUmolL: values[BiomarkerCatalog.Creatinine],
                GlucoseMmolL: values[BiomarkerCatalog.Glucose],
                CrpMgL: values[BiomarkerCatalog.Crp],
                LymphPct: values[BiomarkerCatalog.LymphPct],
                McvFl: values[BiomarkerCatalog.McvFl],
                RdwPct: values[BiomarkerCatalog.RdwPct],
                AlpUL: values[BiomarkerCatalog.AlpUL],
                Wbc10e3Ul: values[BiomarkerCatalog.Wbc10e3Ul],
                AgeYears: age));

            record.Status = RecordStatus.Ready;
            record.ChronologicalAge = age;
            record.BiologicalAge = bioAge;
        }
    }
}
