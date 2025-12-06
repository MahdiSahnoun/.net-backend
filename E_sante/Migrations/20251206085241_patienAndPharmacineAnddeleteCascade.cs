using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_sante.Migrations
{
    /// <inheritdoc />
    public partial class patienAndPharmacineAnddeleteCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ordonnances_Pharmaciens_PharmacienId",
                table: "Ordonnances");

            migrationBuilder.DropIndex(
                name: "IX_Patients_Nom",
                table: "Patients");

            migrationBuilder.AlterColumn<string>(
                name: "Nom",
                table: "Patients",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<int>(
                name: "PharmacienId",
                table: "Patients",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_PharmacienId",
                table: "Patients",
                column: "PharmacienId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ordonnances_Pharmaciens_PharmacienId",
                table: "Ordonnances",
                column: "PharmacienId",
                principalTable: "Pharmaciens",
                principalColumn: "PharmacienId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Patients_Pharmaciens_PharmacienId",
                table: "Patients",
                column: "PharmacienId",
                principalTable: "Pharmaciens",
                principalColumn: "PharmacienId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ordonnances_Pharmaciens_PharmacienId",
                table: "Ordonnances");

            migrationBuilder.DropForeignKey(
                name: "FK_Patients_Pharmaciens_PharmacienId",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_Patients_PharmacienId",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "PharmacienId",
                table: "Patients");

            migrationBuilder.AlterColumn<string>(
                name: "Nom",
                table: "Patients",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Nom",
                table: "Patients",
                column: "Nom");

            migrationBuilder.AddForeignKey(
                name: "FK_Ordonnances_Pharmaciens_PharmacienId",
                table: "Ordonnances",
                column: "PharmacienId",
                principalTable: "Pharmaciens",
                principalColumn: "PharmacienId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
