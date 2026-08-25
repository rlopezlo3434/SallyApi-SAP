using System.Net.Http.Json;
using System.Text.Json;
using AppVentasAPI.Integrations.SAP.MasterData.DTOs;
using AppVentasAPI.Interfaces;

namespace AppVentasAPI.Integrations.SAP.MasterData
{
    public sealed class SapMasterDataService : ISapMasterDataService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<SapMasterDataService> _logger;

        public SapMasterDataService(
            HttpClient httpClient,
            ILogger<SapMasterDataService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<CatalogoVendedorSAPDto> ObtenerCatalogoVendedorSAPAsync(
            int slpCode,
            CancellationToken cancellationToken)
        {
            string relativeUrl = $"preciosclientes/vendedor/{Uri.EscapeDataString(slpCode.ToString())}";
            using HttpResponseMessage response = await _httpClient.GetAsync(
                relativeUrl,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            CatalogoVendedorSAPDto? catalogo;
            try
            {
                catalogo = await response.Content.ReadFromJsonAsync<CatalogoVendedorSAPDto>(
                    cancellationToken: cancellationToken);
            }
            catch (JsonException exception)
            {
                throw new InvalidDataException(
                    "SAP devolvio JSON invalido para el catalogo del vendedor.",
                    exception);
            }

            if (catalogo?.Clientes is null || catalogo.Listas is null)
            {
                throw new InvalidDataException(
                    "SAP no devolvio los arreglos Clientes y Listas requeridos.");
            }

            if (catalogo.Listas.Any(lista => lista.Items is null))
            {
                throw new InvalidDataException(
                    "SAP devolvio una lista de precios sin el arreglo Items.");
            }

            foreach (ClienteMaestroSAPDto cliente in catalogo.Clientes.Where(
                cliente => cliente.SlpCode != slpCode))
            {
                _logger.LogWarning(
                    "Catalogo SAP solicitado para SlpCode {RequestedSlpCode}, pero el cliente {CardCode} pertenece a {ResponseSlpCode}.",
                    slpCode,
                    cliente.CardCode,
                    cliente.SlpCode);
            }

            int itemCount = catalogo.Listas.Sum(lista => lista.Items!.Count);
            _logger.LogInformation(
                "Catalogo SAP del vendedor {SlpCode} obtenido. Clientes: {CustomerCount}, listas: {ListCount}, items: {ItemCount}.",
                slpCode,
                catalogo.Clientes.Count,
                catalogo.Listas.Count,
                itemCount);

            return catalogo;
        }

        public async Task<IReadOnlyList<ClienteMaestroSAPDto>> ObtenerClientesSAPAsync(
            int slpCode,
            CancellationToken cancellationToken)
        {
            string relativeUrl = $"clientes?slpCode={Uri.EscapeDataString(slpCode.ToString())}";
            IReadOnlyList<ClienteMaestroSAPDto> clientes =
                await ObtenerCatalogoSAPAsync<ClienteMaestroSAPDto>(
                    relativeUrl,
                    "clientes",
                    cancellationToken);

            // Defensa adicional: el backend nunca devuelve clientes de otro vendedor.
            return clientes.Where(cliente => cliente.SlpCode == slpCode).ToArray();
        }

        public Task<IReadOnlyList<VendedorMaestroSAPDto>> ObtenerVendedoresSAPAsync(
            CancellationToken cancellationToken)
        {
            return ObtenerCatalogoSAPAsync<VendedorMaestroSAPDto>(
                "Vendedores",
                "vendedores",
                cancellationToken);
        }

        public Task<IReadOnlyList<ListaPrecioMaestraSAPDto>> ObtenerListasPrecioSAPAsync(
            CancellationToken cancellationToken)
        {
            return ObtenerCatalogoSAPAsync<ListaPrecioMaestraSAPDto>(
                "ListasPrecio",
                "listas de precio",
                cancellationToken);
        }

        private async Task<IReadOnlyList<T>> ObtenerCatalogoSAPAsync<T>(
            string relativeUrl,
            string resourceName,
            CancellationToken cancellationToken)
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(
                relativeUrl,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            List<T>? records;
            try
            {
                records = await response.Content.ReadFromJsonAsync<List<T>>(
                    cancellationToken: cancellationToken);
            }
            catch (JsonException exception)
            {
                throw new InvalidDataException(
                    $"SAP devolvió JSON inválido para {resourceName}.",
                    exception);
            }

            if (records is null)
            {
                throw new InvalidDataException(
                    $"SAP devolvió una respuesta vacía o inválida para {resourceName}.");
            }

            _logger.LogInformation(
                "Catálogo SAP {ResourceName} obtenido correctamente. Registros: {Count}",
                resourceName,
                records.Count);

            return records;
        }
    }
}
