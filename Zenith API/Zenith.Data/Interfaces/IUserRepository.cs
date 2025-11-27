using Zenith.Models;

namespace Zenith.Data.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<Guid?> CreateUserAsync(User user);
    }
}