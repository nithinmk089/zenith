using Dapper;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Zenith.Data.Interfaces;
using Zenith.Models;

namespace Zenith.Data.Repositories
{
    public class TemplateRepository : ITemplateRepository
    {
        private readonly string _connectionString;

        public TemplateRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<WorkflowTemplate>> GetAllAsync()
        {
            using (IDbConnection db = new MySqlConnection(_connectionString))
            {
                const string sql = "SELECT Id, Name, Description FROM WorkflowTemplates ORDER BY Id;";
                return await db.QueryAsync<WorkflowTemplate>(sql);
            }
        }
    }
}