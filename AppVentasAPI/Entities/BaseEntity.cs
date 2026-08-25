namespace AppVentasAPI.Entities
{
    public abstract class BaseEntity
    {
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow.AddHours(-5);
        public DateTime? FechaModificacion {  get; set; }
        public string? UsuarioRegistro { get; set; }
        public string? UsuarioModificacion { get; set; }
    }
}
