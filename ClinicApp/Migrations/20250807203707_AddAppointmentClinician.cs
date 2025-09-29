using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicApp.Migrations
{
    /// <inheritdoc />
    public partial class AddAppointmentClinician : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClinicianId",
                table: "Appointments",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 1,
                column: "ClinicianId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 2,
                column: "ClinicianId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 3,
                column: "ClinicianId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 4,
                column: "ClinicianId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 5,
                column: "ClinicianId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 6,
                column: "ClinicianId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 7,
                column: "ClinicianId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 8,
                column: "ClinicianId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 9,
                column: "ClinicianId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Schedules",
                keyColumn: "ScheduleId",
                keyValue: 1,
                column: "DateCreated",
                value: new DateTime(2025, 8, 7, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(7683));

            migrationBuilder.UpdateData(
                table: "Schedules",
                keyColumn: "ScheduleId",
                keyValue: 2,
                column: "DateCreated",
                value: new DateTime(2025, 8, 7, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(7748));

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ClinicianId",
                table: "Appointments",
                column: "ClinicianId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Clinicians_ClinicianId",
                table: "Appointments",
                column: "ClinicianId",
                principalTable: "Clinicians",
                principalColumn: "ClinicianId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Clinicians_ClinicianId",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_ClinicianId",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "ClinicianId",
                table: "Appointments");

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
    }
}
