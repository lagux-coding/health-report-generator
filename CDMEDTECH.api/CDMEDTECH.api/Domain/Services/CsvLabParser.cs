using System.Text;

namespace CDMEDTECH.api.Domain.Services;

/// <summary>
/// Raw string representation of one CSV data row before validation or conversion.
/// </summary>
public sealed record ParsedLabRow(
    int RowNumber,
    bool IsMalformedRow,
    string? MalformedMessage,
    string? ClientCode,
    string? FullName,
    string? Phone,
    string? Dob,
    string? Sex,
    string? SampleDate,
    IReadOnlyDictionary<string, (string? Value, string? Unit)> Biomarkers);

/// <summary>
/// Parses lab-batch CSV streams according to RFC 4180 without altering raw cell values.
/// </summary>
public static class CsvLabParser
{
    private static readonly string[] RequiredColumns =
    [
        "client_code", "full_name", "phone", "dob", "sex", "sample_date",
        "albumin", "albumin_unit",
        "creatinine", "creatinine_unit",
        "glucose", "glucose_unit",
        "crp", "crp_unit",
        "lymph_pct", "mcv_fl", "rdw_pct", "alp_u_l", "wbc_10e3_ul"
    ];

    public static IReadOnlyList<ParsedLabRow> Parse(Stream csvStream)
    {
        using var reader = new StreamReader(csvStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
        var content = reader.ReadToEnd();
        return ParseText(content);
    }

    public static IReadOnlyList<ParsedLabRow> ParseText(string csvText)
    {
        var rawRows = ReadCsvRecords(csvText);
        if (rawRows.Count == 0)
        {
            throw new FormatException("Tệp CSV trống, không có dòng tiêu đề.");
        }

        var headerRow = rawRows[0];
        var headerIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < headerRow.Count; i++)
        {
            var colName = headerRow[i].Trim();
            if (!string.IsNullOrEmpty(colName) && !headerIndex.ContainsKey(colName))
            {
                headerIndex[colName] = i;
            }
        }

        var missingColumns = RequiredColumns.Where(c => !headerIndex.ContainsKey(c)).ToList();
        if (missingColumns.Count > 0)
        {
            throw new FormatException($"Tệp CSV thiếu cột bắt buộc: {string.Join(", ", missingColumns)}.");
        }

        var results = new List<ParsedLabRow>();
        var dataRowNumber = 0;

        for (var i = 1; i < rawRows.Count; i++)
        {
            var fields = rawRows[i];
            if (fields.All(string.IsNullOrWhiteSpace))
            {
                continue;
            }

            dataRowNumber++;
            if (fields.Count != headerRow.Count)
            {
                results.Add(new ParsedLabRow(
                    RowNumber: dataRowNumber,
                    IsMalformedRow: true,
                    MalformedMessage: $"Dòng {dataRowNumber} có {fields.Count} cột, không khớp {headerRow.Count} cột tiêu đề.",
                    ClientCode: GetValueOrNull(fields, headerIndex["client_code"]),
                    FullName: GetValueOrNull(fields, headerIndex["full_name"]),
                    Phone: GetValueOrNull(fields, headerIndex["phone"]),
                    Dob: GetValueOrNull(fields, headerIndex["dob"]),
                    Sex: GetValueOrNull(fields, headerIndex["sex"]),
                    SampleDate: GetValueOrNull(fields, headerIndex["sample_date"]),
                    Biomarkers: new Dictionary<string, (string?, string?)>()));
                continue;
            }

            var biomarkers = new Dictionary<string, (string? Value, string? Unit)>(StringComparer.OrdinalIgnoreCase);
            foreach (var def in BiomarkerCatalog.All)
            {
                var rawVal = GetValueOrNull(fields, headerIndex[def.Code]);
                var rawUnit = def.HasUnitColumn ? GetValueOrNull(fields, headerIndex[$"{def.Code}_unit"]) : null;
                biomarkers[def.Code] = (rawVal, rawUnit);
            }

            results.Add(new ParsedLabRow(
                RowNumber: dataRowNumber,
                IsMalformedRow: false,
                MalformedMessage: null,
                ClientCode: GetValueOrNull(fields, headerIndex["client_code"]),
                FullName: GetValueOrNull(fields, headerIndex["full_name"]),
                Phone: GetValueOrNull(fields, headerIndex["phone"]),
                Dob: GetValueOrNull(fields, headerIndex["dob"]),
                Sex: GetValueOrNull(fields, headerIndex["sex"]),
                SampleDate: GetValueOrNull(fields, headerIndex["sample_date"]),
                Biomarkers: biomarkers));
        }

        return results;
    }

    private static string? GetValueOrNull(IReadOnlyList<string> fields, int index)
    {
        if (index < 0 || index >= fields.Count)
        {
            return null;
        }

        var trimmed = fields[index].Trim();
        return trimmed.Length == 0 ? null : trimmed;
    }

    private static List<List<string>> ReadCsvRecords(string text)
    {
        var records = new List<List<string>>();
        var currentRecord = new List<string>();
        var currentField = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        currentField.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    currentField.Append(c);
                }

                continue;
            }

            switch (c)
            {
                case '"':
                    inQuotes = true;
                    break;
                case ',':
                    currentRecord.Add(currentField.ToString());
                    currentField.Clear();
                    break;
                case '\r':
                    if (i + 1 < text.Length && text[i + 1] == '\n')
                    {
                        i++;
                    }
                    currentRecord.Add(currentField.ToString());
                    currentField.Clear();
                    records.Add(currentRecord);
                    currentRecord = new List<string>();
                    break;
                case '\n':
                    currentRecord.Add(currentField.ToString());
                    currentField.Clear();
                    records.Add(currentRecord);
                    currentRecord = new List<string>();
                    break;
                default:
                    currentField.Append(c);
                    break;
            }
        }

        if (currentField.Length > 0 || currentRecord.Count > 0)
        {
            currentRecord.Add(currentField.ToString());
            records.Add(currentRecord);
        }

        return records;
    }
}
