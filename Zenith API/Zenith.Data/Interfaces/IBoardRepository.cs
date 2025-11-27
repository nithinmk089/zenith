using System.Collections.Generic;
using System.Threading.Tasks;
using Zenith.Data.Repositories;
using Zenith.Models;
using Zenith.Models.DTOs;

namespace Zenith.Data.Interfaces
{
    public interface IBoardRepository
    {
        Task<(IEnumerable<WorkflowState> States, IEnumerable<WorkItemRawDto> WorkItems)> GetBoardDataAsync(Guid projectPublicId, long userId);
    }
}