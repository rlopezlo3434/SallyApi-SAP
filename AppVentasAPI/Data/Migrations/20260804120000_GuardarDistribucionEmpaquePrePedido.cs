using AppVentasAPI.Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppVentasAPI.Data.Migrations
{
    [DbContext(typeof(CoreDBContext))]
    [Migration("20260804120000_GuardarDistribucionEmpaquePrePedido")]
    public partial class GuardarDistribucionEmpaquePrePedido : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('MASTERLOGIC.PrePedidoDetalle', 'DistribucionEmpaque') IS NULL
BEGIN
    ALTER TABLE [MASTERLOGIC].[PrePedidoDetalle]
        ADD [DistribucionEmpaque] BIT NULL;
END;

IF COL_LENGTH('MASTERLOGIC.PrePedidoDetalle', 'CantidadEmpaquesDistribucion') IS NULL
BEGIN
    ALTER TABLE [MASTERLOGIC].[PrePedidoDetalle]
        ADD [CantidadEmpaquesDistribucion] INT NULL;
END;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('MASTERLOGIC.PrePedidoDetalle', 'CantidadEmpaquesDistribucion') IS NOT NULL
BEGIN
    ALTER TABLE [MASTERLOGIC].[PrePedidoDetalle]
        DROP COLUMN [CantidadEmpaquesDistribucion];
END;

IF COL_LENGTH('MASTERLOGIC.PrePedidoDetalle', 'DistribucionEmpaque') IS NOT NULL
BEGIN
    ALTER TABLE [MASTERLOGIC].[PrePedidoDetalle]
        DROP COLUMN [DistribucionEmpaque];
END;");
        }
    }
}
