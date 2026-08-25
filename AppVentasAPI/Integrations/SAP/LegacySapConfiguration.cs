namespace AppVentasAPI.Integrations.SAP
{
    public class UtilsSAP
    {
        // ------ DB SAP DE MP ------
        public static string BDSAPMP = "IA-DECAPOLIS";
        public static string BD_SAP_DEV = string.Empty;

        public static string UserSAP = string.Empty;
        public static string PassSAP = string.Empty;

        // ------ DB SAP PRUEBAS ------
        public static string UrlSAPRegistroOT = string.Empty;
        public static string UrlSAPCambioEstadoOT = string.Empty;
        public static string UrlSAPRegistroRecursosOT = string.Empty;

        public static string ESTADOS_OT_PLANIFICADO = "PLA";
        public static string ESTADOS_OT_LIBERADO = "LIB";
        public static string ESTADOS_OT_CANCELADO = "CAN";
        public static string ESTADOS_OT_CERRADO = "CER";

        public static string UNIDAD_MEDIDA_HORAS = "HRS";
        public static string UNIDAD_MEDIDA_KILOMETRAJE = "KM";

        public static string TIPO_SERVICIO_DIS_COMPRAS = "8";

        public static string TIPO_TRASLADO_DISTRIBUCION = "1";
        public static string TIPO_ZONA_LOCAL = "1";
        public static string TIPO_ZONA_PROVINCIA = "2";
        public static string TIPO_FACTURACION_TARIFADO = "1";
        public static string TIPO_FACTURACION_COTIZADO = "2";
        public static string TIPO_FLOTA_PROPIO = "1";
        public static string TIPO_FLOTA_TERCERO = "2";

        public static string TIPO_OT_DISTRIBUCION = "1";
        public static string TIPO_OT_DESPACHO = "2";
        public static string TIPO_OT_PICKING = "3";
        public static string TIPO_OT_ENSAMBLE = "4";
        public static string TIPO_OT_GESTION_ALMACENES = "5";
        public static string TIPO_OT_RECEPCION = "6";
        public static string TIPO_OT_ESTIBA_DESESTIBA = "7";

        public static string XIMESA_RUC = "C20125508716";
        public static string XIMESA_NAME = "XIMESA S.A.C.";
        public static string XIMESA_DIR = "Av. Nicolas Ayllon 234-Ate-Lima-Lima";

        public static string DECAPOLIS_RUC = "C20514400645";
        public static string DECAPOLIS_NAME = "OPERADOR LOGISTICO DECAPOLIS S.A.C.";
        public static string DECAPOLIS_DIR = "JR. LOS GALLOS LOTE. 2 OTR. SECCION 3 LURIN-LIMA-LIMA-PERU";

        public static string DOCTYPE = "dDocument_Service";
        public static string MOTIVO_TRASLADO = "01";
        public static string TIPODOCUMENTO = "31";
        public static string STATUSDOC = "V";
        public static string DSCRIPTION = "Servicio de Transporte";
        public static string ACCTCODE = "703210020";
        public static string TIPOSERV = "70";
        //public static string TRANSP_CODE = "P20125508716";
        //public static string TRANSP_RUC = "20125508716";
        public static string TRANSP_CODE = "P20514400645";
        public static string TRANSP_RUC = "20514400645";
        public static string TIPO_SALIDA = "TSE";
        public static string TIPO_TRANSF = "01";

        public static string UTR_EXAMPLE_PLACA = "ABC-412";
        public static string UTR_EXAMPLE_MARCA = "ABC-412 VOLVO";






        // ------ RUTA SERVICE LAYER - SAP ------
        // ------ RUTA SERVICE LAYER - SAP PRUEBAS ------
        public static string URL_SAP_PRU = string.Empty;

        // ------ RUTA SERVICE LAYER - GET OT SAP
        public static string URL_SAP_GET_OT = "sml.svc/ORDEN_TRABAJO_GET";

        // ------ DATA PRUEBA -------------
        public static string CODIGO_EMPLEADO = "43117622";

        public static void Configure(IConfiguration configuration)
        {
            IConfigurationSection sap = configuration.GetSection("Sap");
            URL_SAP_PRU = EnsureTrailingSlash(sap["ServiceLayerUrl"]);
            BD_SAP_DEV = sap["CompanyDatabase"] ?? string.Empty;
            UserSAP = sap["Username"] ?? string.Empty;
            PassSAP = sap["Password"] ?? string.Empty;
            UrlSAPRegistroOT = sap["WorkOrderRegistrationUrl"] ?? string.Empty;
            UrlSAPCambioEstadoOT = sap["WorkOrderStatusUrl"] ?? string.Empty;
            UrlSAPRegistroRecursosOT = sap["WorkOrderResourcesUrl"] ?? string.Empty;
        }

        private static string EnsureTrailingSlash(string? value) =>
            string.IsNullOrWhiteSpace(value) ? string.Empty : value.TrimEnd('/') + "/";
    }
}
