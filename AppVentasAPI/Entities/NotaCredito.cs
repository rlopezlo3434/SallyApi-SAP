namespace AppVentasAPI.Entities
{
    public class NotaCredito : BaseEntity
    {
        public int Id { get; set; }
        public string codigo { get; set; }
        public int clienteId {  get; set; }
        public Cliente cliente { get; set; }
        public string descripcion { get; set; }
        public decimal monto {  get; set; }
        public decimal disponible {  get; set; }
        public bool activo {  get; set; }
        
    }
}
