namespace AppVentasAPI.Integrations.OSIS.DTOs
{
    public class ClientesVendedorOSIS
    {
        public string RUC {  get; set; }
        public string Nombre {  get; set; }
        public string CondicionPago {  get; set; }
        public string DescripcionCondicion {  get; set; }
        public string? tipoListaPrecioCodigo {  get; set; }
        public string? tipoListaPrecioDescripcion {  get; set; }
    }
}
