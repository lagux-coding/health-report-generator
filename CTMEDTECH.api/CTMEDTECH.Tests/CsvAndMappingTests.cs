using AutoMapper;
using CTMEDTECH.api.Domain.Services;
using CTMEDTECH.api.Services.Mapping;

namespace CTMEDTECH.Tests;

public class CsvAndMappingTests
{
    [Fact]
    public void LabMappingProfile_Configuration_IsValid()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<LabMappingProfile>());
        config.AssertConfigurationIsValid();
    }

    [Fact]
    public void CsvLabParser_EmptyOrMissingColumns_ThrowsFormatException()
    {
        Assert.Throws<FormatException>(() => CsvLabParser.ParseText(""));
        Assert.Throws<FormatException>(() => CsvLabParser.ParseText("client_code,full_name\nBGT-001,Test"));
    }

    [Fact]
    public void CsvLabParser_HeaderOnlyCsv_ReturnsEmptyRows()
    {
        const string headerOnly =
            "client_code,full_name,phone,dob,sex,sample_date,albumin,albumin_unit,creatinine,creatinine_unit,glucose,glucose_unit,crp,crp_unit,lymph_pct,mcv_fl,rdw_pct,alp_u_l,wbc_10e3_ul\n";

        var rows = CsvLabParser.ParseText(headerOnly);
        Assert.Empty(rows);
    }
}
