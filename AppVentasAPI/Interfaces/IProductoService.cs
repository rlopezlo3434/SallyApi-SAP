using AppVentasAPI.Integrations.OSIS.DTOs;
using AppVentasAPI.Integrations.SAP.DTOs;
using AppVentasAPI.DTOs.Producto.Response;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Interfaces
{
    public interface IProductoService
    {
        Task<object> RegistrarListaSAPAsync(List<ProductoSAP> productosSAP);
        Task<object> Productos(string NombreVendedor);
        Task<ActionResult<object>> ProductoXPaquete(string nombreVendedor);
        Task<List<ProductoListadoOSIS>> ListarProductos(string RUC);
        Task<bool> PermiteDistribucionEmpaque(string codigoProducto);
        Task<List<ColoresListadoProductoDTO>> ListarColoresProducto(string codigoProducto);
        Task<byte[]> ObtenerImagen(string codigo);
        Task<ImportacionProductosResultadoDTO> ImportarProductosExcelAsync(
            Stream archivo,
            CancellationToken cancellationToken = default);
    }
}
