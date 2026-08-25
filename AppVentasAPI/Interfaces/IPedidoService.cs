using AppVentasAPI.Integrations.SAP.DTOs;
using AppVentasAPI.DTOs.Pedido.Request;
using AppVentasAPI.DTOs.Pedido.Response;
using AppVentasAPI.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Interfaces
{
    public interface IPedidoService
    {
        Task<object> RegistrarListaSAPAsync(List<PedidoSAP> pedidosSAP);
        Task<ActionResult<object>> TotalPedidosVendedor(string NombreVendedor);
        Task<ActionResult<object>> PedidosVendedor(string NombreVendedor);
        Task<List<int>> ListaPendientesAsync();
        Task<object> GenerarPedidoAsync(string nombreVendedor, PedidoRegistro request, string user, string password);
        Task<object> GenerarPedidoDesdeDraftAsync(int draftEntry);
        Task<object> EliminarPedidosRechazados(List<int> rechazados);
        //Task<object> GuardarPrePedido(PrePedidoRegistro request);
        Task<object> GenerarPedidoAsyncSP(PedidoRegistroOSIS request, string codigoVendedor);
        Task<ActionResult<object>> ClientesConPedidos(string NombreVendedor);
        Task<ActionResult<object>> PedidosCliente(string ruc);
        Task<int> GuardarPrePedido(PrePedidoRegistroOSIS request);
        Task EnviarPdfPrePedido(int prePedidoId, PrePedidoRegistroOSIS request, byte[] pdfBytes);
        Task EnviarPdfPrePedido(string codigoPrePedido, PrePedidoRegistroOSIS request, byte[] pdfBytes);
        Task EnviarPdfPedido(PrePedidoRegistroOSIS request, byte[] pdfBytes, string? numeroPedido = null);
        Task<List<PrePedidoListadoDTO>> ListarPrePedido(string codigoVendedor);
        Task<PrePedidoDetalleDTO> ObtenerDetallePrePedido(int id);
        Task<bool> MarcarPrePedidoComoTrabajado(int id);
        Task<ActionResult<List<PedidosClienteResponseDTO>>> listadoPedidosCliente(string ruc, string periodoInicio, string periodoFin);

    }
}
