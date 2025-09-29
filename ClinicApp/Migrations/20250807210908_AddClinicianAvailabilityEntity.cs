using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicApp.Migrations
{
    /// <inheritdoc />
    public partial class AddClinicianAvailabilityEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClinicianAvailabilities",
                columns: table => new
                {
                    ClinicianAvailabilityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClinicianId = table.Column<int>(type: "int", nullable: false),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsBooked = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicianAvailabilities", x => x.ClinicianAvailabilityId);
                    table.ForeignKey(
                        name: "FK_ClinicianAvailabilities_Clinicians_ClinicianId",
                        column: x => x.ClinicianId,
                        principalTable: "Clinicians",
                        principalColumn: "ClinicianId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ClinicianAvailabilities",
                columns: new[] { "ClinicianAvailabilityId", "ClinicianId", "EndDateTime", "IsBooked", "StartDateTime" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 8, 8, 9, 30, 0, 0, DateTimeKind.Local), false, new DateTime(2025, 8, 8, 9, 0, 0, 0, DateTimeKind.Local) },
                    { 2, 1, new DateTime(2025, 8, 8, 10, 0, 0, 0, DateTimeKind.Local), false, new DateTime(2025, 8, 8, 9, 30, 0, 0, DateTimeKind.Local) },
                    { 3, 2, new DateTime(2025, 8, 9, 10, 30, 0, 0, DateTimeKind.Local), false, new DateTime(2025, 8, 9, 10, 0, 0, 0, DateTimeKind.Local) }
                });

            migrationBuilder.UpdateData(
                table: "Schedules",
                keyColumn: "ScheduleId",
                keyValue: 1,
                column: "DateCreated",
                value: new DateTime(2025, 8, 7, 17, 9, 8, 160, DateTimeKind.Local).AddTicks(67));

            migrationBuilder.UpdateData(
                table: "Schedules",
                keyColumn: "ScheduleId",
                keyValue: 2,
                column: "DateCreated",
                value: new DateTime(2025, 8, 7, 17, 9, 8, 160, DateTimeKind.Local).AddTicks(113));

            migrationBuilder.CreateIndex(
                name: "IX_ClinicianAvailabilities_ClinicianId",
                table: "ClinicianAvailabilities",
                column: "ClinicianId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClinicianAvailabilities");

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
        }
    }
}
