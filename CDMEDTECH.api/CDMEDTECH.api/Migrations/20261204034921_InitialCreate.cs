using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CDMEDTECH.api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientCode = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ImportBatches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "text", nullable: false),
                    ImportedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TotalRows = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportBatches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LabRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ImportBatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: true),
                    RowNumber = table.Column<int>(type: "integer", nullable: false),
                    ClientCodeRaw = table.Column<string>(type: "text", nullable: true),
                    FullName = table.Column<string>(type: "text", nullable: true),
                    Phone = table.Column<string>(type: "text", nullable: true),
                    SexRaw = table.Column<string>(type: "text", nullable: true),
                    DobRaw = table.Column<string>(type: "text", nullable: true),
                    Dob = table.Column<DateOnly>(type: "date", nullable: true),
                    SampleDateRaw = table.Column<string>(type: "text", nullable: true),
                    SampleDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: false),
                    ChronologicalAge = table.Column<double>(type: "double precision", nullable: true),
                    BiologicalAge = table.Column<double>(type: "double precision", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabRecords_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabRecords_ImportBatches_ImportBatchId",
                        column: x => x.ImportBatchId,
                        principalTable: "ImportBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LabMeasurements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LabRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    BiomarkerCode = table.Column<string>(type: "text", nullable: false),
                    RawValue = table.Column<string>(type: "text", nullable: true),
                    RawUnit = table.Column<string>(type: "text", nullable: true),
                    StandardValue = table.Column<double>(type: "double precision", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabMeasurements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabMeasurements_LabRecords_LabRecordId",
                        column: x => x.LabRecordId,
                        principalTable: "LabRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LabRecordIssues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LabRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                    IssueType = table.Column<string>(type: "text", nullable: false),
                    FieldName = table.Column<string>(type: "text", nullable: false),
                    RawValue = table.Column<string>(type: "text", nullable: true),
                    Message = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabRecordIssues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabRecordIssues_LabRecords_LabRecordId",
                        column: x => x.LabRecordId,
                        principalTable: "LabRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ClientCode",
                table: "Clients",
                column: "ClientCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabMeasurements_LabRecordId_BiomarkerCode",
                table: "LabMeasurements",
                columns: new[] { "LabRecordId", "BiomarkerCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabRecordIssues_LabRecordId",
                table: "LabRecordIssues",
                column: "LabRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_LabRecords_ClientId",
                table: "LabRecords",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_LabRecords_ImportBatchId_ClientId",
                table: "LabRecords",
                columns: new[] { "ImportBatchId", "ClientId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LabMeasurements");

            migrationBuilder.DropTable(
                name: "LabRecordIssues");

            migrationBuilder.DropTable(
                name: "LabRecords");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "ImportBatches");
        }
    }
}
