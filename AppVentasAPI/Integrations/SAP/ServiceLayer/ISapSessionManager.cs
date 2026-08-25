namespace AppVentasAPI.Integrations.SAP.ServiceLayer
{
    public interface ISapSessionManager
    {
        Task EnsureSessionAsync(CancellationToken cancellationToken);
        void InvalidateSession();
    }
}
