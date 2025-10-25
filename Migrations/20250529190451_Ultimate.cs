using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Parqueadero.Migrations
{
    /// <inheritdoc />
    public partial class Ultimate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_PlanEspecialId",
                table: "Usuarios",
                column: "PlanEspecialId");

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_PlanesEspeciales_PlanEspecialId",
                table: "Usuarios",
                column: "PlanEspecialId",
                principalTable: "PlanesEspeciales",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_PlanesEspeciales_PlanEspecialId",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_PlanEspecialId",
                table: "Usuarios");
        }
    }
}
