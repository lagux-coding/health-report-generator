namespace CDMEDTECH.api.Domain.Services;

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
            "Phản ánh lượng đạm chính trong máu, liên quan đến dinh dưỡng và chức năng gan."),
        new(
            Creatinine,
            "Creatinine",
            "µmol/L",
            20,
            1000,
            true,
            "Cho biết khả năng lọc chất thải của thận qua nước tiểu."),
        new(
            Glucose,
            "Đường huyết lúc đói",
            "mmol/L",
            2,
            30,
            true,
            "Đo lượng đường trong máu khi đói để theo dõi chuyển hóa đường."),
        new(
            Crp,
            "CRP (chỉ số viêm)",
            "mg/L",
            0.1,
            300,
            true,
            "Phản ánh mức độ phản ứng viêm trong cơ thể tại thời điểm xét nghiệm."),
        new(
            LymphPct,
            "Tỷ lệ bạch cầu lympho",
            "%",
            1,
            80,
            false,
            "Tỷ lệ tế bào miễn dịch giúp cơ thể bảo vệ trước tác nhân gây hại."),
        new(
            McvFl,
            "Thể tích trung bình hồng cầu (MCV)",
            "fL",
            50,
            130,
            false,
            "Cho biết kích thước trung bình của các tế bào hồng cầu mang oxy."),
        new(
            RdwPct,
            "Độ phân bố kích thước hồng cầu (RDW)",
            "%",
            9,
            30,
            false,
            "Đo mức độ đồng đều về kích thước giữa các tế bào hồng cầu."),
        new(
            AlpUL,
            "Phosphatase kiềm (ALP)",
            "U/L",
            10,
            1000,
            false,
            "Men liên quan đến hoạt động của gan, đường mật và chuyển hóa xương."),
        new(
            Wbc10e3Ul,
            "Số lượng bạch cầu",
            "10³/µL",
            1,
            50,
            false,
            "Tổng số tế bào bạch cầu tham gia bảo vệ miễn dịch của cơ thể.")
    ];

    private static readonly IReadOnlyDictionary<string, BiomarkerDefinition> ByCode =
        All.ToDictionary(x => x.Code, StringComparer.OrdinalIgnoreCase);

    public static BiomarkerDefinition? Find(string code) =>
        ByCode.TryGetValue(code, out var def) ? def : null;
}
