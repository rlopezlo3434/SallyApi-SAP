namespace AppVentasAPI.Entities
{
    public class ProductoXPaquete : BaseEntity
    {
        public int Id { get; set; }
        public int paqueteId { get; set; }
        public Paquete Paquete { get; set; }
        public int productoId {  get; set; }
        public Producto Producto { get; set; }
    }
}
