using AppVentasAPI.Data.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppVentasAPI.Data.Migrations
{
    [DbContext(typeof(CoreDBContext))]
    [Migration("20260805130000_IncluirProductosSinPrecioCatalogo")]
    public partial class IncluirProductosSinPrecioCatalogo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [MASTERLOGIC].[ProductoListaPrecioAppVentas]
(
    @RUC VARCHAR(15)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TIPO_LISTA_CLIENTE CHAR(2);
    DECLARE @LPC_CODLPC_CLIENTE INT;
    DECLARE @LPC_CODLPC_REFERENCIA INT;

    SELECT TOP (1)
        @TIPO_LISTA_CLIENTE = TLP_CODTLP
    FROM XIMESA.dbo.CLIENTES_CIA_CLC
    WHERE CIA_CODCIA = '01'
      AND AUX_CODAUX = @RUC;

    SELECT
        @LPC_CODLPC_CLIENTE = MAX(LPC_CODLPC)
    FROM XIMESA.dbo.LISTA_PRECIO_LPC
    WHERE CIA_CODCIA = '01'
      AND TLP_CODTLP = @TIPO_LISTA_CLIENTE;

    SELECT
        @LPC_CODLPC_REFERENCIA = MAX(LPC_CODLPC)
    FROM XIMESA.dbo.LISTA_PRECIO_LPC
    WHERE CIA_CODCIA = '01'
      AND TLP_CODTLP = '11';

    ;WITH CatalogoProductos AS
    (
        SELECT DISTINCT
            pro.Cod_origen AS PRD_CODPRD
        FROM MASTERLOGIC.ProductoAppVentas pro
        WHERE @TIPO_LISTA_CLIENTE IN ('11', '13')

        UNION

        SELECT DISTINCT
            lpd.PRD_CODPRD
        FROM XIMESA.dbo.LISTA_PRECIO_LPD lpd
        WHERE lpd.CIA_CODCIA = '01'
          AND lpd.LPC_CODLPC = @LPC_CODLPC_REFERENCIA
          AND (
              @TIPO_LISTA_CLIENTE IS NULL
              OR @TIPO_LISTA_CLIENTE NOT IN ('11', '13')
          )
    )
    SELECT DISTINCT
        pro.Cod_origen AS CodOrigen,
        pro.Desc_producto_origen AS DescProductoOrigen,
        pro.Descripcion_sap_codigo_origen AS DescSapCodigoOrigen,
        ISNULL(precioCliente.LPD_VTANAC, 0) AS PrecioVenta,
        CAST(
            ISNULL(precioCliente.LPD_VTANAC, 0)
            * (ISNULL(dsp.dvp_pordes, 0) / 100.0)
            AS DECIMAL(18,3)
        ) AS MontoDescuento,
        CAST(
            ISNULL(precioCliente.LPD_VTANAC, 0)
            - (
                ISNULL(precioCliente.LPD_VTANAC, 0)
                * (ISNULL(dsp.dvp_pordes, 0) / 100.0)
            )
            AS DECIMAL(18,3)
        ) AS PrecioVentaFinal,
        ISNULL(pem.PEM_CANPEM, 1) AS CantidadEmpaque,
        ISNULL(pem.PEM_BULPEM, 1) AS CantidadBulto
    FROM CatalogoProductos catalogo
    INNER JOIN MASTERLOGIC.ProductoAppVentas pro
        ON pro.Cod_origen = catalogo.PRD_CODPRD
    LEFT JOIN XIMESA.dbo.LISTA_PRECIO_LPD precioCliente
        ON precioCliente.CIA_CODCIA = '01'
       AND @TIPO_LISTA_CLIENTE IN ('11', '13')
       AND precioCliente.LPC_CODLPC = @LPC_CODLPC_CLIENTE
       AND precioCliente.PRD_CODPRD = pro.Cod_origen
    LEFT JOIN XIMESA.dbo.PRODUCTO_EMPAQUE_PEM pem
        ON pem.CLE_CODCLE = @TIPO_LISTA_CLIENTE
       AND pem.PRD_CODPRD = pro.Cod_origen
       AND pem.PEM_INDEST = 1
    OUTER APPLY
    (
        SELECT TOP (1)
            d.dvp_pordes
        FROM XIMESA.dbo.DESCUENTO_VOLCOM_PRODUCTO_DVP d
        WHERE d.PRD_CODPRD = pro.Cod_origen
          AND d.CIA_CODCIA = '01'
        ORDER BY d.DVC_NUMDVC DESC
    ) dsp;
END
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE [MASTERLOGIC].[ProductoListaPrecioAppVentas]
(
    @RUC VARCHAR(15)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TIPO_LISTA_CLIENTE CHAR(2);
    DECLARE @LPC_CODLPC_CLIENTE INT;
    DECLARE @LPC_CODLPC_REFERENCIA INT;
    DECLARE @LPC_CODLPC_CATALOGO INT;

    SELECT TOP (1)
        @TIPO_LISTA_CLIENTE = TLP_CODTLP
    FROM XIMESA.dbo.CLIENTES_CIA_CLC
    WHERE CIA_CODCIA = '01'
      AND AUX_CODAUX = @RUC;

    SELECT
        @LPC_CODLPC_CLIENTE = MAX(LPC_CODLPC)
    FROM XIMESA.dbo.LISTA_PRECIO_LPC
    WHERE CIA_CODCIA = '01'
      AND TLP_CODTLP = @TIPO_LISTA_CLIENTE;

    SELECT
        @LPC_CODLPC_REFERENCIA = MAX(LPC_CODLPC)
    FROM XIMESA.dbo.LISTA_PRECIO_LPC
    WHERE CIA_CODCIA = '01'
      AND TLP_CODTLP = '11';

    SET @LPC_CODLPC_CATALOGO = CASE
        WHEN @TIPO_LISTA_CLIENTE IN ('11', '13') THEN @LPC_CODLPC_CLIENTE
        ELSE @LPC_CODLPC_REFERENCIA
    END;

    ;WITH CatalogoProductos AS
    (
        SELECT DISTINCT PRD_CODPRD
        FROM XIMESA.dbo.LISTA_PRECIO_LPD
        WHERE CIA_CODCIA = '01'
          AND LPC_CODLPC = @LPC_CODLPC_CATALOGO
    )
    SELECT DISTINCT
        pro.Cod_origen AS CodOrigen,
        pro.Desc_producto_origen AS DescProductoOrigen,
        pro.Descripcion_sap_codigo_origen AS DescSapCodigoOrigen,
        ISNULL(precioCliente.LPD_VTANAC, 0) AS PrecioVenta,
        CAST(
            ISNULL(precioCliente.LPD_VTANAC, 0)
            * (ISNULL(dsp.dvp_pordes, 0) / 100.0)
            AS DECIMAL(18,3)
        ) AS MontoDescuento,
        CAST(
            ISNULL(precioCliente.LPD_VTANAC, 0)
            - (
                ISNULL(precioCliente.LPD_VTANAC, 0)
                * (ISNULL(dsp.dvp_pordes, 0) / 100.0)
            )
            AS DECIMAL(18,3)
        ) AS PrecioVentaFinal,
        ISNULL(pem.PEM_CANPEM, 1) AS CantidadEmpaque,
        ISNULL(pem.PEM_BULPEM, 1) AS CantidadBulto
    FROM CatalogoProductos catalogo
    INNER JOIN MASTERLOGIC.ProductoAppVentas pro
        ON pro.Cod_origen = catalogo.PRD_CODPRD
    LEFT JOIN XIMESA.dbo.LISTA_PRECIO_LPD precioCliente
        ON precioCliente.CIA_CODCIA = '01'
       AND @TIPO_LISTA_CLIENTE IN ('11', '13')
       AND precioCliente.LPC_CODLPC = @LPC_CODLPC_CLIENTE
       AND precioCliente.PRD_CODPRD = pro.Cod_origen
    LEFT JOIN XIMESA.dbo.PRODUCTO_EMPAQUE_PEM pem
        ON pem.CLE_CODCLE = @TIPO_LISTA_CLIENTE
       AND pem.PRD_CODPRD = pro.Cod_origen
       AND pem.PEM_INDEST = 1
    OUTER APPLY
    (
        SELECT TOP (1)
            d.dvp_pordes
        FROM XIMESA.dbo.DESCUENTO_VOLCOM_PRODUCTO_DVP d
        WHERE d.PRD_CODPRD = pro.Cod_origen
          AND d.CIA_CODCIA = '01'
        ORDER BY d.DVC_NUMDVC DESC
    ) dsp;
END
");
        }
    }
}
