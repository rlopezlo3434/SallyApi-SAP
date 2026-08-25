using AppVentasAPI.Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppVentasAPI.Data.Migrations.AppVentasSap
{
    [DbContext(typeof(AppVentasSapDbContext))]
    [Migration("20260814140000_AgregarCodigoPrePedido")]
    public partial class AgregarCodigoPrePedido : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH(N'dbo.PrePedidoSap', N'CodigoPrePedido') IS NULL
    ALTER TABLE dbo.PrePedidoSap ADD CodigoPrePedido VARCHAR(20) NULL;");

            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.SeqPrePedidoSap', N'SO') IS NULL
    EXEC(N'CREATE SEQUENCE dbo.SeqPrePedidoSap AS BIGINT START WITH 1 INCREMENT BY 1;');");

            migrationBuilder.Sql(@"
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'UX_PrePedidoSap_CodigoPrePedido'
      AND object_id = OBJECT_ID(N'dbo.PrePedidoSap'))
    CREATE UNIQUE INDEX UX_PrePedidoSap_CodigoPrePedido
        ON dbo.PrePedidoSap(CodigoPrePedido)
        WHERE CodigoPrePedido IS NOT NULL;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'UX_PrePedidoSap_CodigoPrePedido'
      AND object_id = OBJECT_ID(N'dbo.PrePedidoSap'))
    DROP INDEX UX_PrePedidoSap_CodigoPrePedido ON dbo.PrePedidoSap;

IF COL_LENGTH(N'dbo.PrePedidoSap', N'CodigoPrePedido') IS NOT NULL
    ALTER TABLE dbo.PrePedidoSap DROP COLUMN CodigoPrePedido;

IF OBJECT_ID(N'dbo.SeqPrePedidoSap', N'SO') IS NOT NULL
    DROP SEQUENCE dbo.SeqPrePedidoSap;");
        }
    }
}
