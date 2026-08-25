using AppVentasAPI.Interfaces;
using B1SLayer;
using Microsoft.Extensions.Options;

namespace AppVentasAPI.Integrations.SAP
{
    public sealed class SapClient : ISapClient
    {
        private readonly SLConnection _connection;

        public SapClient(IOptions<SapSettings> settings)
        {
            SapSettings value = settings.Value;
            _connection = new SLConnection(
                value.ServiceLayerUrl,
                value.CompanyDatabase,
                value.Username,
                value.Password);
        }

        public async Task<List<T>> GetAllAsync<T>(string resource, string? select = null, string? filter = null)
        {
            SLRequest request = _connection.Request(resource);
            if (!string.IsNullOrWhiteSpace(filter)) request = request.Filter(filter);
            if (!string.IsNullOrWhiteSpace(select)) request = request.Select(select);
            return (await request.GetAllAsync<T>()).ToList();
        }
    }
}
