using AppVentasAPI.Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppVentasAPI.Data.Migrations.AppVentasSap
{
    [DbContext(typeof(AppVentasSapDbContext))]
    [Migration("20260813120000_MoverPrePedidoSapADbo")]
    public partial class MoverPrePedidoSapADbo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[MASTERLOGIC].[PrePedidoSapDetalle]', N'U') IS NOT NULL
    ALTER SCHEMA [dbo] TRANSFER [MASTERLOGIC].[PrePedidoSapDetalle];

IF OBJECT_ID(N'[MASTERLOGIC].[PrePedidoSap]', N'U') IS NOT NULL
    ALTER SCHEMA [dbo] TRANSFER [MASTERLOGIC].[PrePedidoSap];");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(name: "MASTERLOGIC");
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[dbo].[PrePedidoSapDetalle]', N'U') IS NOT NULL
    ALTER SCHEMA [MASTERLOGIC] TRANSFER [dbo].[PrePedidoSapDetalle];

IF OBJECT_ID(N'[dbo].[PrePedidoSap]', N'U') IS NOT NULL
    ALTER SCHEMA [MASTERLOGIC] TRANSFER [dbo].[PrePedidoSap];");
        }
    }
}
