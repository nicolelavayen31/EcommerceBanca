using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EcommerceBanca.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarTablasEcommerceYAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_pr_producto_pr_categoria_IdCategoria",
                table: "pr_producto");

            migrationBuilder.DropIndex(
                name: "IX_pr_producto_IdCategoria",
                table: "pr_producto");

            migrationBuilder.AddColumn<int>(
                name: "CategoriaIdCategoria",
                table: "pr_producto",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Usuario",
                table: "lg_log_accion",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Tabla",
                table: "lg_log_accion",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "RegistroId",
                table: "lg_log_accion",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Accion",
                table: "lg_log_accion",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "tr_carrito",
                columns: table => new
                {
                    IdCarrito = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdCliente = table.Column<int>(type: "integer", nullable: false),
                    FeCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EsActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tr_carrito", x => x.IdCarrito);
                });

            migrationBuilder.CreateTable(
                name: "tr_orden",
                columns: table => new
                {
                    IdOrden = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CodigoOrden = table.Column<string>(type: "text", nullable: false),
                    IdCliente = table.Column<int>(type: "integer", nullable: false),
                    Total = table.Column<decimal>(type: "numeric", nullable: false),
                    Estado = table.Column<string>(type: "text", nullable: false),
                    FeOrden = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tr_orden", x => x.IdOrden);
                });

            migrationBuilder.CreateTable(
                name: "tr_carrito_detalle",
                columns: table => new
                {
                    IdCarritoDetalle = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdCarrito = table.Column<int>(type: "integer", nullable: false),
                    IdProducto = table.Column<int>(type: "integer", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tr_carrito_detalle", x => x.IdCarritoDetalle);
                    table.ForeignKey(
                        name: "FK_tr_carrito_detalle_tr_carrito_IdCarrito",
                        column: x => x.IdCarrito,
                        principalTable: "tr_carrito",
                        principalColumn: "IdCarrito",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tr_orden_detalle",
                columns: table => new
                {
                    IdOrdenDetalle = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdOrden = table.Column<int>(type: "integer", nullable: false),
                    IdProducto = table.Column<int>(type: "integer", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "numeric", nullable: false),
                    Subtotal = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tr_orden_detalle", x => x.IdOrdenDetalle);
                    table.ForeignKey(
                        name: "FK_tr_orden_detalle_tr_orden_IdOrden",
                        column: x => x.IdOrden,
                        principalTable: "tr_orden",
                        principalColumn: "IdOrden",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_pr_producto_CategoriaIdCategoria",
                table: "pr_producto",
                column: "CategoriaIdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_tr_carrito_detalle_IdCarrito",
                table: "tr_carrito_detalle",
                column: "IdCarrito");

            migrationBuilder.CreateIndex(
                name: "IX_tr_orden_detalle_IdOrden",
                table: "tr_orden_detalle",
                column: "IdOrden");

            migrationBuilder.AddForeignKey(
                name: "FK_pr_producto_pr_categoria_CategoriaIdCategoria",
                table: "pr_producto",
                column: "CategoriaIdCategoria",
                principalTable: "pr_categoria",
                principalColumn: "IdCategoria",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_pr_producto_pr_categoria_CategoriaIdCategoria",
                table: "pr_producto");

            migrationBuilder.DropTable(
                name: "tr_carrito_detalle");

            migrationBuilder.DropTable(
                name: "tr_orden_detalle");

            migrationBuilder.DropTable(
                name: "tr_carrito");

            migrationBuilder.DropTable(
                name: "tr_orden");

            migrationBuilder.DropIndex(
                name: "IX_pr_producto_CategoriaIdCategoria",
                table: "pr_producto");

            migrationBuilder.DropColumn(
                name: "CategoriaIdCategoria",
                table: "pr_producto");

            migrationBuilder.AlterColumn<string>(
                name: "Usuario",
                table: "lg_log_accion",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Tabla",
                table: "lg_log_accion",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "RegistroId",
                table: "lg_log_accion",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Accion",
                table: "lg_log_accion",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.CreateIndex(
                name: "IX_pr_producto_IdCategoria",
                table: "pr_producto",
                column: "IdCategoria");

            migrationBuilder.AddForeignKey(
                name: "FK_pr_producto_pr_categoria_IdCategoria",
                table: "pr_producto",
                column: "IdCategoria",
                principalTable: "pr_categoria",
                principalColumn: "IdCategoria",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
