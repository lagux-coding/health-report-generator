namespace CTMEDTECH.api.Domain.Services;

/// <summary>
/// A doctor-discussion flag triggered by a standardized biomarker value.
/// </summary>
public sealed record DoctorFlag(string MarkerCode, string Message);

/// <summary>
/// Evaluates the assessment-only doctor flags defined in Section 4.4.
/// </summary>
public static class DoctorFlagEvaluator
{
    public static IReadOnlyList<DoctorFlag> Evaluate(
        double albuminGL,
        double glucoseMmolL,
        double crpMgL,
        double rdwPct)
    {
        var flags = new List<DoctorFlag>();

        if (albuminGL < 35.0)
        {
            flags.Add(new DoctorFlag(
                BiomarkerCatalog.Albumin,
                "Dưới 35: Albumin thấp, nên trao đổi với bác sĩ"));
        }

        if (glucoseMmolL >= 7.0)
        {
            flags.Add(new DoctorFlag(
                BiomarkerCatalog.Glucose,
                "Từ 7,0 trở lên: Đường huyết cao, nên trao đổi với bác sĩ điều trị"));
        }

        if (crpMgL > 5.0)
        {
            flags.Add(new DoctorFlag(
                BiomarkerCatalog.Crp,
                "Trên 5: Chỉ số viêm tăng, nên đo lại sau 2–4 tuần"));
        }

        if (rdwPct >= 14.5)
        {
            flags.Add(new DoctorFlag(
                BiomarkerCatalog.RdwPct,
                "Từ 14,5 trở lên: Bác sĩ nên xem lại công thức máu"));
        }

        return flags;
    }
}
