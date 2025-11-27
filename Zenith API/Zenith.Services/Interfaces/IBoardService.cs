using Zenith.Models.DTOs;

namespace Zenith.Services.Interfaces
{
    public interface IBoardService
    {
        Task<BoardDto?> GetBoardAsync(Guid projectPublicId, long userId);
    }
}