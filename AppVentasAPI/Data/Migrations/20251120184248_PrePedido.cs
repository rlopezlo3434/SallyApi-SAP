using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppVentasAPI.Data.Migrations
{
    public partial class PrePedido : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrePedido",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    uid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    clienteId = table.Column<int>(type: "int", nullable: false),
                    tiendaId = table.Column<int>(type: "int", nullable: false),
                    condicionId = table.Column<int>(type: "int", nullable: false),
                    direccionAdicional = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    correoAdicional = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    observacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    recojoInmediato = table.Column<int>(type: "int", nullable: false),
                    monto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioRegistro = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrePedido", x => x.id);
                    table.ForeignKey(
                        name: "FK_PrePedido_Cliente_clienteId",
                        column: x => x.clienteId,
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PrePedido_CondicionPago_condicionId",
                        column: x => x.condicionId,
                        principalTable: "CondicionPago",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PrePedido_Tiendas_tiendaId",
                        column: x => x.tiendaId,
                        principalTable: "Tiendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductoPorPrePedido",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    productoId = table.Column<int>(type: "int", nullable: false),
                    prePedidoId = table.Column<int>(type: "int", nullable: false),
                    cantidad = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioRegistro = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductoPorPrePedido", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductoPorPrePedido_PrePedido_prePedidoId",
                        column: x => x.prePedidoId,
                        principalTable: "PrePedido",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductoPorPrePedido_Producto_productoId",
                        column: x => x.productoId,
                        principalTable: "Producto",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrePedido_clienteId",
                table: "PrePedido",
                column: "clienteId");

            migrationBuilder.CreateIndex(
                name: "IX_PrePedido_condicionId",
                table: "PrePedido",
                column: "condicionId");

            migrationBuilder.CreateIndex(
                name: "IX_PrePedido_tiendaId",
                table: "PrePedido",
                column: "tiendaId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoPorPrePedido_prePedidoId",
                table: "ProductoPorPrePedido",
                column: "prePedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoPorPrePedido_productoId",
                table: "ProductoPorPrePedido",
                column: "productoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductoPorPrePedido");

            migrationBuilder.DropTable(
                name: "PrePedido");
        }
    }
}
