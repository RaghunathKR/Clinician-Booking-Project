using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicApp.Migrations
{
    /// <inheritdoc />
    public partial class AddClinicianAvailability : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ProfessionalRegistrationNumber",
                table: "Clinicians",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "Clinicians",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Clinicians",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Availability",
                table: "Clinicians",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactNumber",
                table: "Clinicians",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Clinicians",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specialty",
                table: "Clinicians",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkingHours",
                table: "Clinicians",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Clinicians",
                keyColumn: "ClinicianId",
                keyValue: 1,
                columns: new[] { "Availability", "ContactNumber", "Email", "Specialty", "WorkingHours" },
                values: new object[] { "Full Time", "555-0101", "bart.simpson@clinic.com", "Cardiology", "Mon-Fri 9AM-5PM" });

            migrationBuilder.UpdateData(
                table: "Clinicians",
                keyColumn: "ClinicianId",
                keyValue: 2,
                columns: new[] { "Availability", "ContactNumber", "Email", "Specialty", "WorkingHours" },
                values: new object[] { "Part Time", "555-0102", "lisa.simpson@clinic.com", "Neurology", "Mon-Wed 10AM-3PM" });

            migrationBuilder.UpdateData(
                table: "Clinicians",
                keyColumn: "ClinicianId",
                keyValue: 3,
                columns: new[] { "Availability", "ContactNumber", "Email", "Specialty", "WorkingHours" },
                values: new object[] { "Full Time", "555-0103", "maggie.simpson@clinic.com", "Pediatrics", "Mon-Fri 8AM-4PM" });

            migrationBuilder.UpdateData(
                table: "Clinicians",
                keyColumn: "ClinicianId",
                keyValue: 4,
                columns: new[] { "Availability", "ContactNumber", "Email", "Specialty", "WorkingHours" },
                values: new object[] { "Weekends Only", "555-0104", "marge.simpson@clinic.com", "Dermatology", "Sat-Sun 9AM-2PM" });

            migrationBuilder.UpdateData(
                table: "Clinicians",
                keyColumn: "ClinicianId",
                keyValue: 5,
                columns: new[] { "Availability", "ContactNumber", "Email", "Specialty", "WorkingHours" },
                values: new object[] { "On Call", "555-0105", "homer.simpson@clinic.com", "Emergency Medicine", "24/7 Emergency" });

            migrationBuilder.UpdateData(
                table: "Schedules",
                keyColumn: "ScheduleId",
                keyValue: 1,
                column: "DateCreated",
                value: new DateTime(2025, 8, 7, 15, 20, 10, 115, DateTimeKind.Local).AddTicks(5861));

            migrationBuilder.UpdateData(
                table: "Schedules",
                keyColumn: "ScheduleId",
                keyValue: 2,
                column: "DateCreated",
                value: new DateTime(2025, 8, 7, 15, 20, 10, 115, DateTimeKind.Local).AddTicks(5945));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Availability",
                table: "Clinicians");

            migrationBuilder.DropColumn(
                name: "ContactNumber",
                table: "Clinicians");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Clinicians");

            migrationBuilder.DropColumn(
                name: "Specialty",
                table: "Clinicians");

            migrationBuilder.DropColumn(
                name: "WorkingHours",
                table: "Clinicians");

            migrationBuilder.AlterColumn<string>(
                name: "ProfessionalRegistrationNumber",
                table: "Clinicians",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "Clinicians",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Clinicians",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Schedules",
                keyColumn: "ScheduleId",
                keyValue: 1,
                column: "DateCreated",
                value: new DateTime(2024, 12, 10, 19, 33, 19, 375, DateTimeKind.Local).AddTicks(2508));

            migrationBuilder.UpdateData(
                table: "Schedules",
                keyColumn: "ScheduleId",
                keyValue: 2,
                column: "DateCreated",
                value: new DateTime(2024, 12, 10, 19, 33, 19, 375, DateTimeKind.Local).AddTicks(2582));
        }
    }
}
