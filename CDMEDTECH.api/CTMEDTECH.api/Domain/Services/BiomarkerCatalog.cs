namespace CTMEDTECH.api.Domain.Services;

/// <summary>
/// Metadata, plausible range, and client-friendly explanation for one blood biomarker.
/// </summary>
public sealed record BiomarkerDefinition(
    string Code,
    string DisplayName,
    string StandardUnit,
    double MinPlausible,
    double MaxPlausible,
    bool HasUnitColumn,
    string ClientExplanation);

/// <summary>
/// Central definition of the 9 biomarkers used in the assessment (Sections 4.1, 4.2, and 4.4).
/// </summary>
public static class BiomarkerCatalog
{
    public const string Albumin = "albumin";
    public const string Creatinine = "creatinine";
    public const string Glucose = "glucose";
    public const string Crp = "crp";
    public const string LymphPct = "lymph_pct";
    public const string McvFl = "mcv_fl";
    public const string RdwPct = "rdw_pct";
    public const string AlpUL = "alp_u_l";
    public const string Wbc10e3Ul = "wbc_10e3_ul";

    public static IReadOnlyList<BiomarkerDefinition> All { get; } =
    [
        new(
            Albumin,
            "Albumin",
            "g/L",
            20,
            60,
            true,
            "Đạm chính trong máu, phản ánh dinh dưỡng và chức năng gan."),
        new(
            Creatinine,
            "Creatinine",
            "µmol/L",
            20,
            1000,
            true,
            "Đánh giá khả năng lọc chất thải của thận."),
        new(
            Glucose,
            "Đường huyết lúc đói",
            "mmol/L",
            2,
            30,
            true,
            "Đo lượng đường trong máu tại thời điểm nhịn đói."),
        new(
            Crp,
            "CRP (chỉ số viêm)",
            "mg/L",
            0.1,
            300,
            true,
            "Phản ánh mức độ phản ứng viêm trong cơ thể."),
        new(
            LymphPct,
            "Bạch cầu lympho",
            "%",
            1,
            80,
            false,
            "Tỷ lệ tế bào miễn dịch giúp bảo vệ cơ thể."),
        new(
            McvFl,
            "Thể tích hồng cầu (MCV)",
            "fL",
            50,
            130,
            false,
            "Kích thước trung bình của tế bào hồng cầu mang oxy."),
        new(
            RdwPct,
            "Độ đồng đều hồng cầu (RDW)",
            "%",
            9,
            30,
            false,
            "Mức độ đồng đều về kích thước các hồng cầu."),
        new(
            AlpUL,
            "Phosphatase kiềm (ALP)",
            "U/L",
            10,
            1000,
            false,
            "Men liên quan đến gan, đường mật và xương."),
        new(
            Wbc10e3Ul,
            "Số lượng bạch cầu",
            "10³/µL",
            1,
            50,
            false,
            "Tổng số bạch cầu tham gia bảo vệ miễn dịch.")
    ];

    private static readonly IReadOnlyDictionary<string, BiomarkerDefinition> ByCode =
        All.ToDictionary(x => x.Code, StringComparer.OrdinalIgnoreCase);

    public static BiomarkerDefinition? Find(string code) =>
        ByCode.TryGetValue(code, out var def) ? def : null;
}
