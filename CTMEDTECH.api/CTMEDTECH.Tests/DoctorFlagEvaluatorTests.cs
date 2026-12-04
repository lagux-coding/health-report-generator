using CTMEDTECH.api.Domain.Services;

namespace CTMEDTECH.Tests;

public class DoctorFlagEvaluatorTests
{
    [Fact]
    public void Evaluate_BelowOrAboveExactThresholds_MatchesPdfRules()
    {
        // Just safe on every threshold: Albumin=35.0 (<35), Glucose=6.99 (>=7.0), CRP=5.0 (>5), RDW=14.49 (>=14.5)
        var noFlags = DoctorFlagEvaluator.Evaluate(35.0, 6.99, 5.0, 14.49);
        Assert.Empty(noFlags);

        // Exactly crossing each threshold
        var allFlags = DoctorFlagEvaluator.Evaluate(34.99, 7.0, 5.01, 14.5);
        Assert.Equal(4, allFlags.Count);
        Assert.Contains(allFlags, f => f.MarkerCode == BiomarkerCatalog.Albumin && f.Message.Contains("Dưới 35"));
        Assert.Contains(allFlags, f => f.MarkerCode == BiomarkerCatalog.Glucose && f.Message.Contains("Từ 7,0 trở lên"));
        Assert.Contains(allFlags, f => f.MarkerCode == BiomarkerCatalog.Crp && f.Message.Contains("Trên 5"));
        Assert.Contains(allFlags, f => f.MarkerCode == BiomarkerCatalog.RdwPct && f.Message.Contains("Từ 14,5 trở lên"));
    }

    [Fact]
    public void Evaluate_Bgt004Values_TriggersExpectedThreeFlags()
    {
        var flags = DoctorFlagEvaluator.Evaluate(
            albuminGL: 39,
            glucoseMmolL: 7.8,
            crpMgL: 8.0,
            rdwPct: 14.6);

        Assert.Equal(3, flags.Count);
        Assert.DoesNotContain(flags, f => f.MarkerCode == BiomarkerCatalog.Albumin);
        Assert.Contains(flags, f => f.MarkerCode == BiomarkerCatalog.Glucose);
        Assert.Contains(flags, f => f.MarkerCode == BiomarkerCatalog.Crp);
        Assert.Contains(flags, f => f.MarkerCode == BiomarkerCatalog.RdwPct);
    }
}
