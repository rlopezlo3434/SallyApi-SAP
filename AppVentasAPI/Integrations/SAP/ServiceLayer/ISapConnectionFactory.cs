namespace AppVentasAPI.Integrations.SAP.ServiceLayer
{
    public interface ISapConnectionFactory
    {
        Uri CreateEndpoint(string endpoint);
    }
}
