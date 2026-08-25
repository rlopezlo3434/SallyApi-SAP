using AppVentasAPI.Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppVentasAPI.Data.Migrations.AppVentasSap
{
    [DbContext(typeof(AppVentasSapDbContext))]
    [Migration("20260812100000_CrearPrePedidoSap")]
    public partial class CrearPrePedidoSap : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrePedidoSap",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodigoCliente = table.Column<string>(type: "varchar(30)", nullable: false),
                    NombreCliente = table.Column<string>(type: "varchar(200)", nullable: true),
                    CodigoVendedor = table.Column<int>(type: "int", nullable: false),
                    CodigoCondicionPago = table.Column<int>(type: "int", nullable: true),
                    FechaDocumento = table.Column<DateTime>(type: "date", nullable: false),
                    FechaVencimiento = table.Column<DateTime>(type: "date", nullable: true),
                    FechaFactura = table.Column<DateTime>(type: "date", nullable: true),
                    Moneda = table.Column<string>(type: "varchar(10)", nullable: true),
                    Observacion = table.Column<string>(type: "varchar(500)", nullable: true),
                    Estado = table.Column<string>(type: "varchar(20)", nullable: false, defaultValue: "BORRADOR"),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NumeroPedidoSap = table.Column<long>(type: "bigint", nullable: true),
                    DocEntrySap = table.Column<int>(type: "int", nullable: true),
                    CodigoCorrelacionSap = table.Column<string>(type: "varchar(150)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrePedidoSap", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrePedidoSapDetalle",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrePedidoSapId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodigoProducto = table.Column<string>(type: "varchar(50)", nullable: false),
                    CodigoGenerico = table.Column<string>(type: "varchar(50)", nullable: true),
                    DescripcionProducto = table.Column<string>(type: "varchar(500)", nullable: true),
                    Cantidad = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    Moneda = table.Column<string>(type: "varchar(10)", nullable: true),
                    ListNum = table.Column<int>(type: "int", nullable: true),
                    ObservacionProducto = table.Column<string>(type: "varchar(500)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrePedidoSapDetalle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrePedidoSapDetalle_PrePedidoSap_PrePedidoSapId",
                        column: x => x.PrePedidoSapId,
                        principalSchema: "dbo",
                        principalTable: "PrePedidoSap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrePedidoSap_CodigoVendedor_Estado",
                schema: "dbo",
                table: "PrePedidoSap",
                columns: new[] { "CodigoVendedor", "Estado" });

            migrationBuilder.CreateIndex(
                name: "IX_PrePedidoSap_NumeroPedidoSap",
                schema: "dbo",
                table: "PrePedidoSap",
                column: "NumeroPedidoSap");

            migrationBuilder.CreateIndex(
                name: "IX_PrePedidoSapDetalle_PrePedidoSapId",
                schema: "dbo",
                table: "PrePedidoSapDetalle",
                column: "PrePedidoSapId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "PrePedidoSapDetalle", schema: "dbo");
            migrationBuilder.DropTable(name: "PrePedidoSap", schema: "dbo");
        }
    }
}
