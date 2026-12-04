namespace CTMEDTECH.api.Domain.Services;

/// <summary>
/// Input values in standard units required for the biological age calculation.
/// </summary>
public sealed record PhenoAgeInput(
    double AlbuminGL,
    double CreatinineUmolL,
    double GlucoseMmolL,
    double CrpMgL,
    double LymphPct,
    double McvFl,
    double RdwPct,
    double AlpUL,
    double Wbc10e3Ul,
    double AgeYears);

/// <summary>
/// Implements the exact chronological and biological age equations from Section 4.3.
/// </summary>
public static class PhenoAgeCalculator
{
    private const double DaysPerYear = 365.25;
    private const double Gamma = 0.0076927;
    private const double GompertzMonths = 120.0;
    private const double MortalitySlope = 0.090165;

    public static double CalculateChronologicalAge(DateOnly dob, DateOnly sampleDate)
    {
        if (sampleDate <= dob)
        {
            throw new ArgumentOutOfRangeException(nameof(sampleDate), "Sample date must be after date of birth.");
        }

        return (sampleDate.DayNumber - dob.DayNumber) / DaysPerYear;
    }

    public static double CalculateBiologicalAge(PhenoAgeInput input)
    {
        if (input.CrpMgL <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(input.CrpMgL), "CRP must be positive before taking ln.");
        }

        var xb = -19.9067
            - 0.0336 * input.AlbuminGL
            + 0.0095 * input.CreatinineUmolL
            + 0.1953 * input.GlucoseMmolL
            + 0.0954 * Math.Log(input.CrpMgL / 10.0)
            - 0.0120 * input.LymphPct
            + 0.0268 * input.McvFl
            + 0.3306 * input.RdwPct
            + 0.00188 * input.AlpUL
            + 0.0554 * input.Wbc10e3Ul
            + 0.0804 * input.AgeYears;

        var m = 1.0 - Math.Exp(-Math.Exp(xb) * (Math.Exp(GompertzMonths * Gamma) - 1.0) / Gamma);
        if (m <= 0.0 || m >= 1.0 || double.IsNaN(m) || double.IsInfinity(m))
        {
            throw new InvalidOperationException("Biological age calculation produced an out-of-domain mortality score.");
        }

        var biologicalAge = 141.50225 + Math.Log(-0.00553 * Math.Log(1.0 - m)) / MortalitySlope;
        if (double.IsNaN(biologicalAge) || double.IsInfinity(biologicalAge))
        {
            throw new InvalidOperationException("Biological age calculation did not produce a finite number.");
        }

        return biologicalAge;
    }

    public static double RoundForDisplay(double value, int decimals = 1) =>
        Math.Round(value, decimals, MidpointRounding.AwayFromZero);
}
