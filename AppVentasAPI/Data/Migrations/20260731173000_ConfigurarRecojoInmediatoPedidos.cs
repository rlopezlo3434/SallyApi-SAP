using AppVentasAPI.Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppVentasAPI.Data.Migrations
{
    [DbContext(typeof(CoreDBContext))]
    [Migration("20260731173000_ConfigurarRecojoInmediatoPedidos")]
    public partial class ConfigurarRecojoInmediatoPedidos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(ConstruirProcedimientoGenerarPedido(incluirRecojoInmediato: true));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(ConstruirProcedimientoGenerarPedido(incluirRecojoInmediato: false));
        }

        private static string ConstruirProcedimientoGenerarPedido(bool incluirRecojoInmediato)
        {
            string parametroRecojo = incluirRecojoInmediato
                ? ",\n    @PPC_FLGENT BIT = 0"
                : string.Empty;
            string valorRecojo = incluirRecojoInmediato
                ? "CASE WHEN @PPC_FLGENT = 1 THEN '1' ELSE '0' END"
                : "0";

            return $@"
ALTER PROCEDURE [MASTERLOGIC].[GenerarPedidoAppVentas]
(
    @AUX_CODAUX VARCHAR(20),
    @CPA_CODCPA VARCHAR(10),
    @PPC_OBSPED NVARCHAR(500),
    @VDE_CODVDE NVARCHAR(10),
    @productos NVARCHAR(MAX){parametroRecojo}
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @fecha DATETIME = GETDATE();
    DECLARE @numero VARCHAR(25);
    SET @numero = LEFT(
        FORMAT(GETDATE(), 'ddMMyyyyHHmmss') +
        RIGHT('000' + CAST(DATEPART(MILLISECOND, GETDATE()) AS VARCHAR), 3) +
        RIGHT('000' + CAST(ABS(CHECKSUM(NEWID())) % 1000 AS VARCHAR), 3),
        18
    );
    DECLARE @CodigoGenerado VARCHAR(20);

    WHILE 1 = 1
    BEGIN
        SET @CodigoGenerado = 'APP_' + LEFT(REPLACE(NEWID(), '-', ''), 4);

        IF NOT EXISTS (
            SELECT 1
            FROM XIMESA_APP.dbo.APP_PEDIDOS_VENTA_PPC
            WHERE PPC_NUMPPC = @CodigoGenerado
              AND YEAR(PPC_FECDOC) = YEAR(GETDATE())
              AND PPD_SUBREA IS NULL
        )
            BREAK;
    END

    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM OPENJSON(@productos))
        BEGIN
            RAISERROR('No se enviaron productos', 16, 1);
            ROLLBACK;
            RETURN;
        END;

        SELECT *
        INTO #ProductosInput
        FROM OPENJSON(@productos)
        WITH (
            PRD_CODPRD VARCHAR(50),
            PRD_CANSOL INT,
            PRECIO DECIMAL(18,3),
            IMPORTE DECIMAL(18,3),
            DESCUENTO DECIMAL(18,3),
            OBSERVACION_PRODUCTO NVARCHAR(500)
        );

        IF EXISTS (
            SELECT 1
            FROM #ProductosInput
            WHERE PRECIO IS NULL OR PRECIO <= 0
        )
        BEGIN
            RAISERROR('Productos con precio inválido', 16, 1);
            ROLLBACK;
            RETURN;
        END;

        DECLARE @TotalDescuento DECIMAL(18,3);
        SELECT @TotalDescuento = ISNULL(SUM(PRD_CANSOL * DESCUENTO), 0)
        FROM #ProductosInput;

        DECLARE @TotalImporte DECIMAL(18,3);
        SELECT @TotalImporte = ISNULL(SUM(PRD_CANSOL * PRECIO), 0)
        FROM #ProductosInput;

        INSERT INTO XIMESA_APP.dbo.APP_PEDIDOS_VENTA_PPC
        (
            AUX_CODAUX,
            CPA_CODCPA,
            PRD_CODPRD,
            PRD_CANSOL,
            PPD_OBSPPD,
            PRD_PREUNI,
            PRD_IMPTOT,
            PPC_NUMPPC,
            PPC_FECDOC,
            PPC_OBSPED,
            VDE_CODVDE,
            PPC_LT1PPC,
            PPC_LG1PPC,
            PRD_SUBTOT,
            PEM_CANPEM,
            PEM_CALPEM,
            PEM_CALOSI,
            PEM_PEMOSI,
            PPC_FLGENT,
            PPC_TOTDSC,
            PPC_NUMPPC2
        )
        SELECT
            @AUX_CODAUX,
            @CPA_CODCPA,
            PRD_CODPRD,
            PRD_CANSOL,
            ISNULL(OBSERVACION_PRODUCTO, ''),
            PRECIO,
            @TotalImporte,
            @CodigoGenerado,
            @fecha,
            @PPC_OBSPED,
            @VDE_CODVDE,
            0,
            0,
            PRD_CANSOL * PRECIO,
            1,
            1,
            1,
            0,
            {valorRecojo},
            @TotalDescuento,
            @numero
        FROM #ProductosInput;

        SELECT @CodigoGenerado AS NumeroPedido;
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        DECLARE @msg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@msg, 16, 1);
    END CATCH;
END";
        }
    }
}
