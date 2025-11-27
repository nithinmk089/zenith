using Dapper;
using MySql.Data.MySqlClient;
using System.Data;
using Zenith.Data.Interfaces;
using Zenith.Models.DTOs;

namespace Zenith.Data.Repositories
{
    public class WorkItemRepository : IWorkItemRepository
    {
        private readonly string _connectionString;
        public WorkItemRepository(string connStr) { _connectionString = connStr; }
        public async Task UpdateStateAsync(Guid workItemPublicId, Guid newStatePublicId, long userId)
        {
            using (var db = new MySqlConnection(_connectionString))
            {
                await db.ExecuteAsync("sp_UpdateWorkItemState",
                    new { p_WorkItemPublicId = workItemPublicId, p_NewStatePublicId = newStatePublicId, p_UserId = userId },
                    commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<(Guid workItemPublicId, Guid statePublicId)> CreateAsync(Guid projectPublicId, string title, long userId)
        {
            using (var db = new MySqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("p_ProjectPublicId", projectPublicId.ToString());
                parameters.Add("p_Title", title);
                parameters.Add("p_CreatorUserId", userId);
                parameters.Add("p_NewWorkItemPublicId", dbType: DbType.String, direction: ParameterDirection.Output, size: 36);
                parameters.Add("p_StatePublicId", dbType: DbType.String, direction: ParameterDirection.Output, size: 36);

                await db.ExecuteAsync("sp_CreateWorkItem", parameters, commandType: CommandType.StoredProcedure);

                return (
                    new Guid(parameters.Get<string>("p_NewWorkItemPublicId")),
                    new Guid(parameters.Get<string>("p_StatePublicId"))
                );
            }
        }
        public async Task<WorkItemDetailsDto?> GetDetailsByPublicIdAsync(Guid publicId)
        {
            using (var db = new MySqlConnection(_connectionString))
            {
                return await db.QuerySingleOrDefaultAsync<WorkItemDetailsDto>(
                    "sp_GetWorkItemDetailsByPublicId",
                    new { p_WorkItemPublicId = publicId.ToString() },
                    commandType: CommandType.StoredProcedure);
            }
        }
        public async Task UpdateDetailsAsync(Guid publicId, string title, string? description, Guid? assigneeUserPublicId, long userId)
        {
            using (var db = new MySqlConnection(_connectionString))
            {
                await db.ExecuteAsync("sp_UpdateWorkItemDetails",
                    new
                    {
                        p_WorkItemPublicId = publicId,
                        p_Title = title,
                        p_Description = description,
                        p_AssigneeUserPublicId = assigneeUserPublicId,
                        p_UserId = userId
                    },
                    commandType: CommandType.StoredProcedure);
            }
        }
    }
}