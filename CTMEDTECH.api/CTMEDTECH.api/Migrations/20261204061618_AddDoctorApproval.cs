using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CTMEDTECH.api.Migrations
{
    /// <inheritdoc />
    public partial class AddDoctorApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DoctorApprovedAtUtc",
                table: "LabRecords",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDoctorApproved",
                table: "LabRecords",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DoctorApprovedAtUtc",
                table: "LabRecords");

            migrationBuilder.DropColumn(
                name: "IsDoctorApproved",
                table: "LabRecords");
        }
    }
}
