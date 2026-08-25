namespace AppVentasAPI.DTOs.Cliente.Request
{
    public class ClienteRegistro
    {
        public int Id { get; set; }
        public int Tienda { get; set; }
        public int Condicion { get; set; }
        public int? Paquete { get; set; }
        public string? DireccionAdicional { get; set; }
        public string? CorreoAdicional { get; set; }
        public string? lat {  get; set; }
        public string? lng {  get; set; }
    }
}
