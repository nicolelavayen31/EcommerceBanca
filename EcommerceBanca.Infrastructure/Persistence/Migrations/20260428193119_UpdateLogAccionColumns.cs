using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcommerceBanca.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLogAccionColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DatosAnteriores",
                table: "lg_log_accion",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DatosNuevos",
                table: "lg_log_accion",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegistroId",
                table: "lg_log_accion",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tabla",
                table: "lg_log_accion",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DatosAnteriores",
                table: "lg_log_accion");

            migrationBuilder.DropColumn(
                name: "DatosNuevos",
                table: "lg_log_accion");

            migrationBuilder.DropColumn(
                name: "RegistroId",
                table: "lg_log_accion");

            migrationBuilder.DropColumn(
                name: "Tabla",
                table: "lg_log_accion");
        }
    }
}
