using CDMEDTECH.api.Domain.Services;

namespace CDMEDTECH.Tests;

public class UnitConverterTests
{
    [Theory]
    [InlineData(BiomarkerCatalog.Albumin, 44, "g/L", 44)]
    [InlineData(BiomarkerCatalog.Albumin, 4.1, " g/dL ", 41)]
    [InlineData(BiomarkerCatalog.Albumin, 4.1, "G/DL", 41)]
    [InlineData(BiomarkerCatalog.Creatinine, 70, "umol/L", 70)]
    [InlineData(BiomarkerCatalog.Creatinine, 70, "\u00B5mol/L", 70)] // Micro sign
    [InlineData(BiomarkerCatalog.Creatinine, 70, "\u03BCmol/L", 70)] // Greek mu
    [InlineData(BiomarkerCatalog.Creatinine, 1.1, "mg/dL", 97.262)]
    [InlineData(BiomarkerCatalog.Glucose, 5.2, "mmol/L", 5.2)]
    [InlineData(BiomarkerCatalog.Glucose, 112, "mg/dL", 112.0 / 18.016)]
    [InlineData(BiomarkerCatalog.Crp, 1.2, "mg/L", 1.2)]
    [InlineData(BiomarkerCatalog.Crp, 0.4, "mg/dL", 4.0)]
    [InlineData(BiomarkerCatalog.RdwPct, 12.8, null, 12.8)]
    public void ToStandardUnit_ValidInputs_ConvertsExactly(
        string code,
        double rawValue,
        string? rawUnit,
        double expectedStandard)
    {
        var result = UnitConverter.ToStandardUnit(code, rawValue, rawUnit);

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedStandard, result.StandardValue, precision: 6);
    }

    [Theory]
    [InlineData(BiomarkerCatalog.Albumin, 44, "mg/dL")]
    [InlineData(BiomarkerCatalog.Creatinine, 70, "mmol/L")]
    [InlineData(BiomarkerCatalog.Glucose, 5.2, "g/L")]
    [InlineData(BiomarkerCatalog.Crp, 1.2, "ug/mL")]
    [InlineData(BiomarkerCatalog.Glucose, 5.2, "")]
    [InlineData(BiomarkerCatalog.Glucose, 5.2, null)]
    public void ToStandardUnit_UnsupportedOrMissingUnit_ReturnsFailure(
        string code,
        double rawValue,
        string? rawUnit)
    {
        var result = UnitConverter.ToStandardUnit(code, rawValue, rawUnit);

        Assert.False(result.IsSuccess);
        Assert.False(string.IsNullOrWhiteSpace(result.ErrorMessage));
    }
}
