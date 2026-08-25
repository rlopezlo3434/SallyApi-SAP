using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppVentasAPI.Data.Migrations
{
    public partial class TablaTienda : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ListaPrecioDetalle_ListaPrecio_listaPrecioid",
                table: "ListaPrecioDetalle");

            migrationBuilder.DropTable(
                name: "ClienteTienda");

            migrationBuilder.RenameColumn(
                name: "listaPrecioid",
                table: "ListaPrecioDetalle",
                newName: "listaPrecioId");

            migrationBuilder.RenameIndex(
                name: "IX_ListaPrecioDetalle_listaPrecioid",
                table: "ListaPrecioDetalle",
                newName: "IX_ListaPrecioDetalle_listaPrecioId");

            migrationBuilder.AddColumn<bool>(
                name: "paquete",
                table: "CondicionPago",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Tiendas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    nombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    direccion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    clienteId = table.Column<int>(type: "int", nullable: false),
                    ubigeo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioRegistro = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tiendas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tiendas_Cliente_clienteId",
                        column: x => x.clienteId,
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tiendas_clienteId",
                table: "Tiendas",
                column: "clienteId");

            migrationBuilder.AddForeignKey(
                name: "FK_ListaPrecioDetalle_ListaPrecio_listaPrecioId",
                table: "ListaPrecioDetalle",
                column: "listaPrecioId",
                principalTable: "ListaPrecio",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ListaPrecioDetalle_ListaPrecio_listaPrecioId",
                table: "ListaPrecioDetalle");

            migrationBuilder.DropTable(
                name: "Tiendas");

            migrationBuilder.DropColumn(
                name: "paquete",
                table: "CondicionPago");

            migrationBuilder.RenameColumn(
                name: "listaPrecioId",
                table: "ListaPrecioDetalle",
                newName: "listaPrecioid");

            migrationBuilder.RenameIndex(
                name: "IX_ListaPrecioDetalle_listaPrecioId",
                table: "ListaPrecioDetalle",
                newName: "IX_ListaPrecioDetalle_listaPrecioid");

            migrationBuilder.CreateTable(
                name: "ClienteTienda",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NombreTienda = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClienteTienda", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClienteTienda_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClienteTienda_ClienteId",
                table: "ClienteTienda",
                column: "ClienteId");

            migrationBuilder.AddForeignKey(
                name: "FK_ListaPrecioDetalle_ListaPrecio_listaPrecioid",
                table: "ListaPrecioDetalle",
                column: "listaPrecioid",
                principalTable: "ListaPrecio",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
