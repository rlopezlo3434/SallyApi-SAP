using AppVentasAPI.DTOs.Pedido.Request;
using AppVentasAPI.DTOs.Pedido.Response;
using AppVentasAPI.Integrations.SAP.Orders;

namespace AppVentasAPI.Interfaces
{
    public interface IPrePedidoSapService
    {
        Task<CrearPrePedidoSapResponseDto> SaveAsync(
            GuardarPrePedidoSapRequest request,
            CancellationToken cancellationToken);
        Task<PrePedidoSapDto?> GetDetailAsync(
            Guid id,
            int codigoVendedor,
            CancellationToken cancellationToken);
        Task<IReadOnlyList<PrePedidoSapResumenDto>> ListAsync(
            int codigoVendedor,
            DateTime desde,
            DateTime hasta,
            CancellationToken cancellationToken);
        Task<SapOrderResponse> SendAsync(
            Guid id,
            string codigoCorrelacion,
            CancellationToken cancellationToken);
        Task SendPdfAsync(
            Guid id,
            PrePedidoRegistroOSIS request,
            byte[] pdfBytes,
            CancellationToken cancellationToken);
    }
}
