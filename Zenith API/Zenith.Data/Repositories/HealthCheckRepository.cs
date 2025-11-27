using Dapper;
using MySql.Data.MySqlClient;
using System.Data;
using Zenith.Data.Interfaces;

namespace Zenith.Data.Repositories
{
    public class HealthCheckRepository : IHealthCheckRepository
    {
        private readonly string _connectionString;
        public HealthCheckRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<string> GetDatabaseStatusAsync()
        {
            using (IDbConnection db = new MySqlConnection(_connectionString))
            {
                return await db.QuerySingleAsync<string>(
                    "sp_HealthCheck",
                    commandType: CommandType.StoredProcedure);
            }
        }
    }
}