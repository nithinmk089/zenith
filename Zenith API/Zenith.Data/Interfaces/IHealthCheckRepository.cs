namespace Zenith.Data.Interfaces
{
    public interface IHealthCheckRepository
    {
        Task<string> GetDatabaseStatusAsync();
    }
}