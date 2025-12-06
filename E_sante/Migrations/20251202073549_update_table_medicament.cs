using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_sante.Migrations
{
    /// <inheritdoc />
    public partial class update_table_medicament : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "etat",
                table: "Medicaments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "photo",
                table: "Medicaments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "etat",
                table: "Medicaments");

            migrationBuilder.DropColumn(
                name: "photo",
                table: "Medicaments");
        }
    }
}
