namespace Zenith.Services.Interfaces
{
    public interface IHealthCheckService
    {
        Task<string> CheckHealthAsync();
    }
}