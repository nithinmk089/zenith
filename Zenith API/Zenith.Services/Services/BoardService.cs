using Zenith.Data.Interfaces;
using Zenith.Models.DTOs;
using Zenith.Services.Interfaces;

namespace Zenith.Services.Services
{
    public class BoardService : IBoardService
    {
        private readonly IBoardRepository _boardRepository;

        public BoardService(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public async Task<BoardDto?> GetBoardAsync(Guid projectPublicId, long userId)
        {
            var (states, workItems) = await _boardRepository.GetBoardDataAsync(projectPublicId, userId);

            if (!states.Any())
            {
                return null;
            }

            var workItemsByState = workItems.ToLookup(wi => wi.StatePublicId);

            var stateDtos = states.Select(s => new WorkflowStateDto(
                s.PublicId,
                s.Name,
                s.Order,
                workItemsByState[s.PublicId].Select(wi => new WorkItemDto(wi.PublicId, wi.Title, wi.StatePublicId, wi.AssigneeName)).ToList()
            )).ToList();

            return new BoardDto(stateDtos);
        }
    }
}