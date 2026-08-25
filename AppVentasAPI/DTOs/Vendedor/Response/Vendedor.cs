namespace AppVentasAPI.DTOs.Vendedor.Response
{
    public class Vendedor
    {
        public int ID { get; set; }
        public string NumeroDocumento { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public decimal Presupuesto { get; set; }
        public decimal Avance { get; set; }
        public DateTime Periodo { get; set; }
        public string Imagen { get; set; }
    }
}
