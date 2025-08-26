using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppointmentBookingSystemRepository.Migrations
{
    /// <inheritdoc />
    public partial class m10addtempstartendTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BreakDate",
                table: "ProviderBreaks",
                newName: "Date");

            migrationBuilder.AddColumn<TimeOnly>(
                name: "TodaysEndTime",
                table: "ProviderAvailabilities",
                type: "time without time zone",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "TodaysStartTime",
                table: "ProviderAvailabilities",
                type: "time without time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TodaysEndTime",
                table: "ProviderAvailabilities");

            migrationBuilder.DropColumn(
                name: "TodaysStartTime",
                table: "ProviderAvailabilities");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "ProviderBreaks",
                newName: "BreakDate");
        }
    }
}
