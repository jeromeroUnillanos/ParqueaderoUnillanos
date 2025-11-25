using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Parqueadero.Migrations
{
    /// <inheritdoc />
    public partial class EnhancedRelationsAndIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cobros_Descuentos_DescuentoId",
                table: "Cobros");

            migrationBuilder.DropForeignKey(
                name: "FK_Cobros_Tarifas_TarifaId",
                table: "Cobros");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Zonas_ZonaId",
                table: "Reservas");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Empresas_EmpresaId",
                table: "Usuarios");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_PlanesEspeciales_PlanEspecialId",
                table: "Usuarios");

            migrationBuilder.AlterColumn<decimal>(
                name: "Longitud",
                table: "Parqueaderos",
                type: "numeric(9,6)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<decimal>(
                name: "Latitud",
                table: "Parqueaderos",
                type: "numeric(9,6)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_Placa",
                table: "Vehiculos",
                column: "Placa",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reserva_VehiculoId_Estado",
                table: "Reservas",
                columns: new[] { "VehiculoId", "Estado" });

            migrationBuilder.AddForeignKey(
                name: "FK_Cobros_Descuentos_DescuentoId",
                table: "Cobros",
                column: "DescuentoId",
                principalTable: "Descuentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Cobros_Tarifas_TarifaId",
                table: "Cobros",
                column: "TarifaId",
                principalTable: "Tarifas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Zonas_ZonaId",
                table: "Reservas",
                column: "ZonaId",
                principalTable: "Zonas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Empresas_EmpresaId",
                table: "Usuarios",
                column: "EmpresaId",
                principalTable: "Empresas",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_PlanesEspeciales_PlanEspecialId",
                table: "Usuarios",
                column: "PlanEspecialId",
                principalTable: "PlanesEspeciales",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cobros_Descuentos_DescuentoId",
                table: "Cobros");

            migrationBuilder.DropForeignKey(
                name: "FK_Cobros_Tarifas_TarifaId",
                table: "Cobros");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Zonas_ZonaId",
                table: "Reservas");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Empresas_EmpresaId",
                table: "Usuarios");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_PlanesEspeciales_PlanEspecialId",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Vehiculos_Placa",
                table: "Vehiculos");

            migrationBuilder.DropIndex(
                name: "IX_Reserva_VehiculoId_Estado",
                table: "Reservas");

            migrationBuilder.AlterColumn<decimal>(
                name: "Longitud",
                table: "Parqueaderos",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(9,6)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Latitud",
                table: "Parqueaderos",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(9,6)");

            migrationBuilder.AddForeignKey(
                name: "FK_Cobros_Descuentos_DescuentoId",
                table: "Cobros",
                column: "DescuentoId",
                principalTable: "Descuentos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cobros_Tarifas_TarifaId",
                table: "Cobros",
                column: "TarifaId",
                principalTable: "Tarifas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Zonas_ZonaId",
                table: "Reservas",
                column: "ZonaId",
                principalTable: "Zonas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Empresas_EmpresaId",
                table: "Usuarios",
                column: "EmpresaId",
                principalTable: "Empresas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_PlanesEspeciales_PlanEspecialId",
                table: "Usuarios",
                column: "PlanEspecialId",
                principalTable: "PlanesEspeciales",
                principalColumn: "Id");
        }
    }
}
