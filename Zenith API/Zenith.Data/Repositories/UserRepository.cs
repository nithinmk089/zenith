// In: Zenith.Data/Repositories/UserRepository.cs
using Dapper;
using MySql.Data.MySqlClient;
using System.Data;
using Zenith.Data.Interfaces;
using Zenith.Models;

namespace Zenith.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            using (IDbConnection db = new MySqlConnection(_connectionString))
            {
                return await db.QuerySingleOrDefaultAsync<User>("sp_GetUserByEmail",
                    new { p_Email = email },
                    commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<Guid?> CreateUserAsync(User user)
        {
            using (IDbConnection db = new MySqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("p_FirstName", user.FirstName);
                parameters.Add("p_LastName", user.LastName);
                parameters.Add("p_Email", user.Email);
                parameters.Add("p_PasswordHash", user.PasswordHash);

                var publicId = await db.QuerySingleOrDefaultAsync<Guid?>(
                    "sp_CreateUser",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return publicId;
            }
        }
    }
}