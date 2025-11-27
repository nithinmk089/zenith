using Zenith.Models;

namespace Zenith.Services.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}