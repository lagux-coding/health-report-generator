namespace CTMEDTECH.api.Domain.Services;

/// <summary>
/// Result of converting a raw biomarker measurement to its standard unit.
/// </summary>
public sealed record UnitConversionResult(bool IsSuccess, double StandardValue, string? ErrorMessage)
{
    public static UnitConversionResult Success(double value) => new(true, value, null);
    public static UnitConversionResult Failure(string error) => new(false, 0, error);
}

/// <summary>
/// Normalizes and converts accepted biomarker units using exact factors from Section 4.2.
/// </summary>
public static class UnitConverter
{
    private static readonly IReadOnlyDictionary<(string Code, string Unit), Func<double, double>> Converters =
        new Dictionary<(string, string), Func<double, double>>
        {
            [(BiomarkerCatalog.Albumin, "g/l")] = static v => v,
            [(BiomarkerCatalog.Albumin, "g/dl")] = static v => v * 10.0,

            [(BiomarkerCatalog.Creatinine, "umol/l")] = static v => v,
            [(BiomarkerCatalog.Creatinine, "mg/dl")] = static v => v * 88.42,

            [(BiomarkerCatalog.Glucose, "mmol/l")] = static v => v,
            [(BiomarkerCatalog.Glucose, "mg/dl")] = static v => v / 18.016,

            [(BiomarkerCatalog.Crp, "mg/l")] = static v => v,
            [(BiomarkerCatalog.Crp, "mg/dl")] = static v => v * 10.0,
        };

    public static string NormalizeUnit(string? unit) =>
        (unit ?? string.Empty)
            .Trim()
            .ToLowerInvariant()
            .Replace('\u00B5', 'u') // Micro sign µ
            .Replace('\u03BC', 'u'); // Greek small letter mu μ

    public static UnitConversionResult ToStandardUnit(string biomarkerCode, double rawValue, string? rawUnit)
    {
        var definition = BiomarkerCatalog.Find(biomarkerCode);
        if (definition is null)
        {
            return UnitConversionResult.Failure($"Chỉ số không hợp lệ: {biomarkerCode}.");
        }

        if (!definition.HasUnitColumn)
        {
            return UnitConversionResult.Success(rawValue);
        }

        if (string.IsNullOrWhiteSpace(rawUnit))
        {
            return UnitConversionResult.Failure($"Thiếu đơn vị cho chỉ số {definition.DisplayName}.");
        }

        var normalizedUnit = NormalizeUnit(rawUnit);
        if (Converters.TryGetValue((definition.Code, normalizedUnit), out var convert))
        {
            return UnitConversionResult.Success(convert(rawValue));
        }

        return UnitConversionResult.Failure(
            $"Đơn vị '{rawUnit.Trim()}' của {definition.DisplayName} không nằm trong danh sách được chấp nhận.");
    }
}
