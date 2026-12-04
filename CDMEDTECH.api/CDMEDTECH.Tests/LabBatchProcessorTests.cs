using CDMEDTECH.api.Domain.Enums;
using CDMEDTECH.api.Domain.Services;

namespace CDMEDTECH.Tests;

public class LabBatchProcessorTests
{
    private const string Header =
        "client_code,full_name,phone,dob,sex,sample_date,albumin,albumin_unit,creatinine,creatinine_unit,glucose,glucose_unit,crp,crp_unit,lymph_pct,mcv_fl,rdw_pct,alp_u_l,wbc_10e3_ul";

    [Fact]
    public void Process_SampleBatchCsv_ClassifiesAllSevenClientsCorrectly()
    {
        const string sampleCsv = """
            client_code,full_name,phone,dob,sex,sample_date,albumin,albumin_unit,creatinine,creatinine_unit,glucose,glucose_unit,crp,crp_unit,lymph_pct,mcv_fl,rdw_pct,alp_u_l,wbc_10e3_ul
            BGT-001,Trần Thị Mẫu,+84-000-000-001,1968-04-12,F,2026-11-20,44,g/L,70,umol/L,5.2,mmol/L,1.2,mg/L,32,90,12.8,70,5.8
            BGT-002,Nguyễn Văn Thử,+84-000-000-002,1959-09-30,M,2026-11-21,4.1,g/dL,1.1,mg/dL,112,mg/dL,3.5,mg/L,25,93,13.9,88,7.1
            BGT-003,Lê Thị Ví Dụ,+84-000-000-003,1972-01-05,F,2026-11-22,46,g/L,62,umol/L,4.9,mmol/L,0.4,mg/dL,35,88,12.4,61,5.1
            BGT-004,Phạm Văn Giả,+84-000-000-004,1955-06-18,M,2026-11-22,39,g/L,115,umol/L,7.8,mmol/L,8.0,mg/L,20,96,14.6,104,8.4
            BGT-005,Hoàng Thị Mô Phỏng,+84-000-000-005,1963-02-28,F,2026-11-23,43,g/L,68,umol/L,5.0,mmol/L,<0.2,mg/L,30,91,13.0,66,6.0
            BGT-006,Đỗ Văn Hư Cấu,+84-000-000-006,1961-12-01,M,2026-11-23,42,g/L,88,umol/L,5.6,mmol/L,2.1,mg/L,28,92,,79,6.6
            BGT-007,Vũ Thị Thí Điểm,+84-000-000-007,1966-07-15,F,2026-11-24,45,g/L,64,umol/L,52,mmol/L,1.0,mg/L,33,89,12.9,58,5.4
            BGT-002,Nguyễn Văn Thử,+84-000-000-002,1959-09-30,M,2026-11-21,4.1,g/dL,1.1,mg/dL,118,mg/dL,3.5,mg/L,25,93,13.9,88,7.1
            """;
        var rows = CsvLabParser.ParseText(sampleCsv);
        var results = LabBatchProcessor.Process(rows);

        Assert.Equal(8, results.Count);

        var bgt001 = results.Single(r => r.NormalizedClientCode == "BGT-001");
        Assert.Equal(RecordStatus.Ready, bgt001.Status);
        Assert.Equal(48.4, PhenoAgeCalculator.RoundForDisplay(bgt001.BiologicalAge!.Value, 1));

        var bgt002Rows = results.Where(r => r.NormalizedClientCode == "BGT-002").ToList();
        Assert.Equal(2, bgt002Rows.Count);
        Assert.All(bgt002Rows, r =>
        {
            Assert.Equal(RecordStatus.NeedsReview, r.Status);
            Assert.Null(r.BiologicalAge);
            Assert.Contains(r.Issues, i => i.IssueType == IssueType.DuplicateConflict && i.Message.Contains("glucose"));
        });

        var bgt003 = results.Single(r => r.NormalizedClientCode == "BGT-003");
        Assert.Equal(RecordStatus.Ready, bgt003.Status);
        Assert.Equal(4.0, bgt003.Measurements.Single(m => m.BiomarkerCode == BiomarkerCatalog.Crp).StandardValue!.Value, 4);
        Assert.Equal(41.0, PhenoAgeCalculator.RoundForDisplay(bgt003.BiologicalAge!.Value, 1));

        var bgt004 = results.Single(r => r.NormalizedClientCode == "BGT-004");
        Assert.Equal(RecordStatus.Ready, bgt004.Status);
        Assert.Equal(86.4, PhenoAgeCalculator.RoundForDisplay(bgt004.BiologicalAge!.Value, 1));

        var bgt005 = results.Single(r => r.NormalizedClientCode == "BGT-005");
        Assert.Equal(RecordStatus.NeedsReview, bgt005.Status);
        Assert.Null(bgt005.BiologicalAge);
        Assert.Contains(bgt005.Issues, i => i.IssueType == IssueType.InvalidNumber && i.FieldName == BiomarkerCatalog.Crp && i.RawValue == "<0.2");

        var bgt006 = results.Single(r => r.NormalizedClientCode == "BGT-006");
        Assert.Equal(RecordStatus.MissingData, bgt006.Status);
        Assert.Null(bgt006.BiologicalAge);
        Assert.Contains(bgt006.Issues, i => i.IssueType == IssueType.MissingValue && i.FieldName == BiomarkerCatalog.RdwPct);

        var bgt007 = results.Single(r => r.NormalizedClientCode == "BGT-007");
        Assert.Equal(RecordStatus.NeedsReview, bgt007.Status);
        Assert.Null(bgt007.BiologicalAge);
        Assert.Contains(bgt007.Issues, i => i.IssueType == IssueType.OutOfRange && i.FieldName == BiomarkerCatalog.Glucose);
    }

    [Fact]
    public void Process_SameClientDifferentSampleDates_BothReady()
    {
        var csv = string.Join("\n",
            Header,
            "TST-001,Nguyen A,+84-000,1965-05-10,M,2026-10-01,44,g/L,70,umol/L,5.2,mmol/L,1.2,mg/L,32,90,12.8,70,5.8",
            "TST-001,Nguyen A,+84-000,1965-05-10,M,2026-11-01,44,g/L,70,umol/L,5.3,mmol/L,1.3,mg/L,32,90,12.8,70,5.8");

        var results = LabBatchProcessor.Process(CsvLabParser.ParseText(csv));

        Assert.Equal(2, results.Count);
        Assert.All(results, r => Assert.Equal(RecordStatus.Ready, r.Status));
    }

    [Fact]
    public void Process_IdenticalDuplicateSameDate_NeedsReview()
    {
        var row = "TST-002,Tran B,+84-000,1960-01-01,F,2026-11-10,44,g/L,70,umol/L,5.2,mmol/L,1.2,mg/L,32,90,12.8,70,5.8";
        var csv = string.Join("\n", Header, row, row);

        var results = LabBatchProcessor.Process(CsvLabParser.ParseText(csv));

        Assert.All(results, r =>
        {
            Assert.Equal(RecordStatus.NeedsReview, r.Status);
            Assert.Null(r.BiologicalAge);
            Assert.Contains(r.Issues, i => i.IssueType == IssueType.DuplicateConflict);
        });
    }

    [Fact]
    public void Process_UnsupportedUnit_And_CombinedMissingPlusOutOfRange_NeedsReviewWithAllIssues()
    {
        var csv = string.Join("\n",
            Header,
            "TST-003,Le C,+84-000,1960-01-01,M,2026-11-10,44,g/L,70,mmol/L,5.2,mmol/L,1.2,mg/L,32,90,12.8,70,5.8",
            "TST-004,Pham D,+84-000,1960-01-01,F,2026-11-10,19.9,g/L,70,umol/L,5.2,mmol/L,1.2,mg/L,32,90,,70,5.8");

        var results = LabBatchProcessor.Process(CsvLabParser.ParseText(csv));

        var r3 = results[0];
        Assert.Equal(RecordStatus.NeedsReview, r3.Status);
        Assert.Contains(r3.Issues, i => i.IssueType == IssueType.UnsupportedUnit && i.FieldName == "creatinine_unit");

        var r4 = results[1];
        Assert.Equal(RecordStatus.NeedsReview, r4.Status);
        Assert.Null(r4.BiologicalAge);
        Assert.Contains(r4.Issues, i => i.IssueType == IssueType.OutOfRange && i.FieldName == BiomarkerCatalog.Albumin);
        Assert.Contains(r4.Issues, i => i.IssueType == IssueType.MissingValue && i.FieldName == BiomarkerCatalog.RdwPct);
    }

    [Fact]
    public void Process_QuotedFieldsInvalidDatesAndMalformedRow_HandledSafelyWithoutCrashing()
    {
        var csv = string.Join("\n",
            Header,
            "TST-005,\"Hoang, Thi E\",+84-000,1968-04-12,F,2026-11-20,44,g/L,70,umol/L,5.2,mmol/L,1.2,mg/L,32,90,12.8,70,5.8",
            "TST-006,Bad Date,+84-000,2026-12-01,M,2026-11-20,44,g/L,70,umol/L,5.2,mmol/L,1.2,mg/L,32,90,12.8,70,5.8",
            "TST-007,BadRow,123");

        var results = LabBatchProcessor.Process(CsvLabParser.ParseText(csv));

        Assert.Equal(3, results.Count);
        Assert.Equal(RecordStatus.Ready, results[0].Status);
        Assert.Equal("Hoang, Thi E", results[0].FullName);

        Assert.Equal(RecordStatus.NeedsReview, results[1].Status);
        Assert.Contains(results[1].Issues, i => i.IssueType == IssueType.InvalidDate);

        Assert.Equal(RecordStatus.NeedsReview, results[2].Status);
        Assert.Contains(results[2].Issues, i => i.IssueType == IssueType.InvalidRow);
    }

    [Fact]
    public void Process_MissingUnitWhenValuePresent_ReturnsMissingData()
    {
        var csv = string.Join("\n",
            Header,
            "TST-008,Do F,+84-000,1968-04-12,F,2026-11-20,44,,70,umol/L,5.2,mmol/L,1.2,mg/L,32,90,12.8,70,5.8");

        var results = LabBatchProcessor.Process(CsvLabParser.ParseText(csv));

        var r = Assert.Single(results);
        Assert.Equal(RecordStatus.MissingData, r.Status);
        Assert.Contains(r.Issues, i => i.IssueType == IssueType.MissingValue && i.FieldName == "albumin_unit");
    }

    [Fact]
    public void Process_SameClientDifferentDatesWithConflictingDemographics_NeedsReview()
    {
        var csv = string.Join("\n",
            Header,
            "TST-009,Nguyen X,+84-000,1960-01-01,M,2026-10-01,44,g/L,70,umol/L,5.2,mmol/L,1.2,mg/L,32,90,12.8,70,5.8",
            "TST-009,Nguyen X,+84-000,1962-01-01,M,2026-11-01,44,g/L,70,umol/L,5.2,mmol/L,1.2,mg/L,32,90,12.8,70,5.8");

        var results = LabBatchProcessor.Process(CsvLabParser.ParseText(csv));

        Assert.Equal(2, results.Count);
        Assert.All(results, r =>
        {
            Assert.Equal(RecordStatus.NeedsReview, r.Status);
            Assert.Null(r.BiologicalAge);
            Assert.Contains(r.Issues, i => i.IssueType == IssueType.DuplicateConflict && i.FieldName == "client_demographics");
        });
    }
}
