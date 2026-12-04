using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MandagsSpil.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameWeaponNumberToDisplayOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Number",
                table: "Weapons",
                newName: "DisplayOrder");

            migrationBuilder.RenameIndex(
                name: "IX_Weapons_Nation_Number",
                table: "Weapons",
                newName: "IX_Weapons_Nation_DisplayOrder");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DisplayOrder",
                table: "Weapons",
                newName: "Number");

            migrationBuilder.RenameIndex(
                name: "IX_Weapons_Nation_DisplayOrder",
                table: "Weapons",
                newName: "IX_Weapons_Nation_Number");
        }
    }
}
