namespace AppVentasAPI.Entities
{
    public sealed class PedidoSap
    {
        public Guid Id { get; set; }
        public int DocEntry { get; set; }
        public int DocNum { get; set; }
        public string CodigoCorrelacion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
    }
}
