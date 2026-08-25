namespace AppVentasAPI.Integrations.OSIS.DTOs
{
    public class ProductoVendedorOSIS
    {
        public string code { get; set; }
        public string nombre { get; set; }
        public string ruc {  get; set; }
        public string imagen { get; set; }
        public string integrador { get; set; }
        public string empaque { get; set; }
        public string bulto { get; set; }
        public string descripcion { get; set; }
        public string descripcionIntegrador { get; set; }
        public int surtido { get; set; }
        public string listaPrecio { get; set; }
        public decimal precio { get; set; }
    }
}
