using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_sante.Migrations
{
    /// <inheritdoc />
    public partial class ordanncemedicament_clé_primére : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrdonnanceMedicamentId",
                table: "OrdonnanceMedicaments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrdonnanceMedicamentId",
                table: "OrdonnanceMedicaments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
