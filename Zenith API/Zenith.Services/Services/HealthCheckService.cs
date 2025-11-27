using Zenith.Data.Interfaces;
using Zenith.Services.Interfaces;

namespace Zenith.Services.Services
{
    public class HealthCheckService : IHealthCheckService
    {
        private readonly IHealthCheckRepository _healthCheckRepository;

        public HealthCheckService(IHealthCheckRepository healthCheckRepository)
        {
            _healthCheckRepository = healthCheckRepository;
        }

        public async Task<string> CheckHealthAsync()
        {
            try
            {
                string dbStatus = await _healthCheckRepository.GetDatabaseStatusAsync();
                return $"API is running. Database status: {dbStatus}";
            }
            catch (Exception ex)
            {
                return $"API is running, but failed to connect to the database: {ex.Message}";
            }
        }
    }
}