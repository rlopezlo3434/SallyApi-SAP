namespace AppVentasAPI.Integrations.OSIS.DTOs
{
    public class DatosVendedorOSIS
    {
        public string id { get; set; }
        public string codigoVendedor {  get; set; }
        public int dni { get; set; }
        public string nombre { get; set; }
        public string cargo { get; set; }
        public string canal { get; set; }
        public decimal presupuesto { get; set; }
        public decimal avance { get; set; }
        public decimal monto { get; set; }
        public string foto {  get; set; }
    }
}
