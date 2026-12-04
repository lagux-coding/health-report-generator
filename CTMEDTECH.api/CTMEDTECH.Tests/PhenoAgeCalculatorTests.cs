using CTMEDTECH.api.Domain.Services;

namespace CTMEDTECH.Tests;

public class PhenoAgeCalculatorTests
{
    [Fact]
    public void Calculate_Bgt001_MatchesPdfReference()
    {
        var age = PhenoAgeCalculator.CalculateChronologicalAge(
            new DateOnly(1968, 4, 12),
            new DateOnly(2026, 11, 20));

        var bioAge = PhenoAgeCalculator.CalculateBiologicalAge(new PhenoAgeInput(
            AlbuminGL: 44,
            CreatinineUmolL: 70,
            GlucoseMmolL: 5.2,
            CrpMgL: 1.2,
            LymphPct: 32,
            McvFl: 90,
            RdwPct: 12.8,
            AlpUL: 70,
            Wbc10e3Ul: 5.8,
            AgeYears: age));

        Assert.Equal(58.61, PhenoAgeCalculator.RoundForDisplay(age, 2));
        Assert.Equal(48.4, PhenoAgeCalculator.RoundForDisplay(bioAge, 1));
    }

    [Fact]
    public void Calculate_Bgt002_Glucose112_MatchesPdfReference()
    {
        var age = PhenoAgeCalculator.CalculateChronologicalAge(
            new DateOnly(1959, 9, 30),
            new DateOnly(2026, 11, 21));

        var alb = UnitConverter.ToStandardUnit(BiomarkerCatalog.Albumin, 4.1, "g/dL");
        var creat = UnitConverter.ToStandardUnit(BiomarkerCatalog.Creatinine, 1.1, "mg/dL");
        var gluc = UnitConverter.ToStandardUnit(BiomarkerCatalog.Glucose, 112, "mg/dL");
        var crp = UnitConverter.ToStandardUnit(BiomarkerCatalog.Crp, 3.5, "mg/L");

        var bioAge = PhenoAgeCalculator.CalculateBiologicalAge(new PhenoAgeInput(
            AlbuminGL: alb.StandardValue,
            CreatinineUmolL: creat.StandardValue,
            GlucoseMmolL: gluc.StandardValue,
            CrpMgL: crp.StandardValue,
            LymphPct: 25,
            McvFl: 93,
            RdwPct: 13.9,
            AlpUL: 88,
            Wbc10e3Ul: 7.1,
            AgeYears: age));

        Assert.Equal(67.14, PhenoAgeCalculator.RoundForDisplay(age, 2));
        Assert.Equal(70.4, PhenoAgeCalculator.RoundForDisplay(bioAge, 1));
    }

    [Fact]
    public void Calculate_Bgt003_And_Bgt004_ProduceExpectedValues()
    {
        var age003 = PhenoAgeCalculator.CalculateChronologicalAge(
            new DateOnly(1972, 1, 5),
            new DateOnly(2026, 11, 22));
        var crp003 = UnitConverter.ToStandardUnit(BiomarkerCatalog.Crp, 0.4, "mg/dL").StandardValue;
        var bio003 = PhenoAgeCalculator.CalculateBiologicalAge(new PhenoAgeInput(
            46, 62, 4.9, crp003, 35, 88, 12.4, 61, 5.1, age003));

        Assert.Equal(54.88, PhenoAgeCalculator.RoundForDisplay(age003, 2));
        Assert.Equal(41.0, PhenoAgeCalculator.RoundForDisplay(bio003, 1));

        var age004 = PhenoAgeCalculator.CalculateChronologicalAge(
            new DateOnly(1955, 6, 18),
            new DateOnly(2026, 11, 22));
        var bio004 = PhenoAgeCalculator.CalculateBiologicalAge(new PhenoAgeInput(
            39, 115, 7.8, 8.0, 20, 96, 14.6, 104, 8.4, age004));

        Assert.Equal(71.43, PhenoAgeCalculator.RoundForDisplay(age004, 2));
        Assert.Equal(86.4, PhenoAgeCalculator.RoundForDisplay(bio004, 1));
    }

    [Fact]
    public void CalculateChronologicalAge_SampleBeforeOrEqualDob_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            PhenoAgeCalculator.CalculateChronologicalAge(
                new DateOnly(1970, 1, 1),
                new DateOnly(1970, 1, 1)));
    }
}
