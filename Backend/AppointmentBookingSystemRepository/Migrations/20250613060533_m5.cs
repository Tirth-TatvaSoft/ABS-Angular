using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppointmentBookingSystemRepository.Migrations
{
    /// <inheritdoc />
    public partial class m5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkingDayMapping_ProviderAvailabilities_ProviderAvailabili~",
                table: "WorkingDayMapping");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkingDayMapping",
                table: "WorkingDayMapping");

            migrationBuilder.RenameTable(
                name: "WorkingDayMapping",
                newName: "WorkingDayMappings");

            migrationBuilder.RenameIndex(
                name: "IX_WorkingDayMapping_ProviderAvailabilityId",
                table: "WorkingDayMappings",
                newName: "IX_WorkingDayMappings_ProviderAvailabilityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkingDayMappings",
                table: "WorkingDayMappings",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkingDayMappings_ProviderAvailabilities_ProviderAvailabil~",
                table: "WorkingDayMappings",
                column: "ProviderAvailabilityId",
                principalTable: "ProviderAvailabilities",
                principalColumn: "AvailabilityId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkingDayMappings_ProviderAvailabilities_ProviderAvailabil~",
                table: "WorkingDayMappings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkingDayMappings",
                table: "WorkingDayMappings");

            migrationBuilder.RenameTable(
                name: "WorkingDayMappings",
                newName: "WorkingDayMapping");

            migrationBuilder.RenameIndex(
                name: "IX_WorkingDayMappings_ProviderAvailabilityId",
                table: "WorkingDayMapping",
                newName: "IX_WorkingDayMapping_ProviderAvailabilityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkingDayMapping",
                table: "WorkingDayMapping",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkingDayMapping_ProviderAvailabilities_ProviderAvailabili~",
                table: "WorkingDayMapping",
                column: "ProviderAvailabilityId",
                principalTable: "ProviderAvailabilities",
                principalColumn: "AvailabilityId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
