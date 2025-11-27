using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Zenith.Data.Interfaces;
using Zenith.Models;
using Zenith.Models.DTOs;

namespace Zenith.Data.Repositories
{

    public class BoardRepository : IBoardRepository
    {
        private readonly string _connectionString;

        public BoardRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<(IEnumerable<WorkflowState> States, IEnumerable<WorkItemRawDto> WorkItems)> GetBoardDataAsync(Guid projectPublicId, long userId)
        {
            using (var db = new MySqlConnection(_connectionString))
            {
                var p = new { p_ProjectPublicId = projectPublicId.ToString(), p_UserId = userId };
                using (var multi = await db.QueryMultipleAsync("sp_GetBoardDataByProjectPublicId", p, commandType: CommandType.StoredProcedure))
                {
                    var states = await multi.ReadAsync<WorkflowState>();
                    var workItems = await multi.ReadAsync<WorkItemRawDto>();
                    return (states, workItems);
                }
            }
        }
    }
}