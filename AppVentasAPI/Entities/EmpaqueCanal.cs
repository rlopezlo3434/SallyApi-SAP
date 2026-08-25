namespace AppVentasAPI.Entities
{
    public class EmpaqueCanal : BaseEntity
    {
        public int Id { get; set; }
        public int idListaPrecio { get; set; }
        public Canal Canal { get; set; }
        public Producto Producto { get; set; }
        public decimal precio {  get; set; }
        public int empaque { get; set; }
        public int bulto {  get; set; }

    }
}
