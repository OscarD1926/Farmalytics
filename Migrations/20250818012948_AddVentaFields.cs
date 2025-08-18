using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Farmalytics.Migrations
{
    /// <inheritdoc />
    public partial class AddVentaFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Cantidad",
                table: "Ventas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MedicamentoId",
                table: "Ventas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_MedicamentoId",
                table: "Ventas",
                column: "MedicamentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Medicamentos_MedicamentoId",
                table: "Ventas",
                column: "MedicamentoId",
                principalTable: "Medicamentos",
                principalColumn: "MedicamentoId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Medicamentos_MedicamentoId",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_MedicamentoId",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "Cantidad",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "MedicamentoId",
                table: "Ventas");
        }
    }
}
