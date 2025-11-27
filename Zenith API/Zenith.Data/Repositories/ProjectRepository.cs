using Dapper;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Zenith.Data.Interfaces;
using Zenith.Models;
using Zenith.Models.DTOs;

namespace Zenith.Data.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly string _connectionString;

        public ProjectRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(long userId)
        {
            using (IDbConnection db = new MySqlConnection(_connectionString))
            {
                return await db.QueryAsync<Project>("sp_GetProjectsByUserId",
                    new { p_UserId = userId },
                    commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<Guid> CreateProjectAsync(Project project, int templateId)
        {
            using (IDbConnection db = new MySqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("p_Name", project.Name);
                parameters.Add("p_Description", project.Description);
                parameters.Add("p_OwnerUserId", project.OwnerUserId);
                parameters.Add("p_TemplateId", templateId);
                parameters.Add("p_NewPublicId", dbType: DbType.String, direction: ParameterDirection.Output, size: 36);

                await db.ExecuteAsync("sp_CreateProject", parameters, commandType: CommandType.StoredProcedure);

                string newPublicId = parameters.Get<string>("p_NewPublicId");
                return new Guid(newPublicId);
            }
        }
        public async Task<Project?> GetProjectByPublicIdAsync(Guid publicId, long userId)
        {
            using (IDbConnection db = new MySqlConnection(_connectionString))
            {
                return await db.QuerySingleOrDefaultAsync<Project>("sp_GetProjectByPublicId",
                    new { p_PublicId = publicId.ToString(), p_UserId = userId },
                    commandType: CommandType.StoredProcedure);
            }
        }
        public async Task UpdateDetailsAsync(Guid publicId, string name, string? description, long userId)
        {
            using (var db = new MySqlConnection(_connectionString))
            {
                await db.ExecuteAsync("sp_UpdateProjectDetails",
                    new { p_ProjectPublicId = publicId, p_Name = name, p_Description = description, p_UserId = userId },
                    commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<IEnumerable<ProjectMemberDto>> GetProjectMembersAsync(Guid projectPublicId)
        {
            using (var db = new MySqlConnection(_connectionString))
            {
                return await db.QueryAsync<ProjectMemberDto>("sp_GetProjectMembers",
                    new { p_ProjectPublicId = projectPublicId.ToString() },
                    commandType: CommandType.StoredProcedure);
            }
        }
    }
}