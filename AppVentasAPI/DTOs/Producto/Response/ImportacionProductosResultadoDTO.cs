namespace AppVentasAPI.DTOs.Producto.Response
{
    public sealed class ImportacionProductosResultadoDTO
    {
        public int FilasLeidas { get; init; }
        public int FilasInsertadas { get; init; }
        public int FilasVaciasIgnoradas { get; init; }
    }
}
