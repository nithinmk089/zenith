using Zenith.Models;
using Zenith.Models.DTOs;

namespace Zenith.Data.Interfaces
{
    public interface IWorkItemRepository
    {
        Task UpdateStateAsync(Guid workItemPublicId, Guid newStatePublicId, long userId);
        Task<(Guid workItemPublicId, Guid statePublicId)> CreateAsync(Guid projectPublicId, string title, long userId);
        Task<WorkItemDetailsDto?> GetDetailsByPublicIdAsync(Guid publicId);
        Task UpdateDetailsAsync(Guid publicId, string title, string? description, Guid? assigneeUserPublicId, long userId);
    }
}