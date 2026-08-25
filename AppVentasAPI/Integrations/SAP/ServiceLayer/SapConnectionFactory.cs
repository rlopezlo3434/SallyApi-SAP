using Microsoft.Extensions.Options;
using AppVentasAPI.Integrations.SAP.Orders;

namespace AppVentasAPI.Integrations.SAP.ServiceLayer
{
    public sealed class SapConnectionFactory : ISapConnectionFactory
    {
        private readonly SapOrderSettings _settings;

        public SapConnectionFactory(IOptions<SapOrderSettings> options)
        {
            _settings = options.Value;
        }

        public Uri CreateEndpoint(string endpoint)
        {
            if (string.IsNullOrWhiteSpace(_settings.ServiceLayerUrl))
                throw new InvalidOperationException("La URL de SAP Service Layer no esta configurada.");
            if (string.IsNullOrWhiteSpace(endpoint))
                throw new InvalidOperationException("El endpoint de SAP no esta configurado.");

            return new Uri(
                new Uri(_settings.ServiceLayerUrl.TrimEnd('/') + "/"),
                endpoint.TrimStart('/'));
        }
    }
}
