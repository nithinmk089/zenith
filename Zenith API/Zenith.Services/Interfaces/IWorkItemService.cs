using Zenith.Models.DTOs;

namespace Zenith.Services.Interfaces
{
    public interface IWorkItemService
    {
        Task UpdateWorkItemStateAsync(Guid workItemPublicId, Guid newStatePublicId, long userId);
        Task<CreateWorkItemResultDto> CreateWorkItemAsync(Guid projectPublicId, string title, long userId);
        Task<WorkItemDetailsDto?> GetWorkItemDetailsAsync(Guid publicId);
        Task UpdateWorkItemDetailsAsync(Guid publicId, UpdateWorkItemDetailsDto dto, long userId);
    }
}