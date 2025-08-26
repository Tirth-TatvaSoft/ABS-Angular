using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AppointmentBookingSystemRepository.Migrations
{
    /// <inheritdoc />
    public partial class m4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DayOfWeek",
                table: "ProviderAvailabilities");

            migrationBuilder.AddColumn<bool>(
                name: "IsAvailable",
                table: "ProviderAvailabilities",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "WorkingDayMapping",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProviderAvailabilityId = table.Column<int>(type: "integer", nullable: false),
                    WeekDay = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkingDayMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkingDayMapping_ProviderAvailabilities_ProviderAvailabili~",
                        column: x => x.ProviderAvailabilityId,
                        principalTable: "ProviderAvailabilities",
                        principalColumn: "AvailabilityId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkingDayMapping_ProviderAvailabilityId",
                table: "WorkingDayMapping",
                column: "ProviderAvailabilityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkingDayMapping");

            migrationBuilder.DropColumn(
                name: "IsAvailable",
                table: "ProviderAvailabilities");

            migrationBuilder.AddColumn<int>(
                name: "DayOfWeek",
                table: "ProviderAvailabilities",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
