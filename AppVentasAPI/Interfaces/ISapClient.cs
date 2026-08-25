namespace AppVentasAPI.Interfaces
{
    public interface ISapClient
    {
        Task<List<T>> GetAllAsync<T>(string resource, string? select = null, string? filter = null);
    }
}
