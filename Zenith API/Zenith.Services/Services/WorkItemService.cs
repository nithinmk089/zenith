using Zenith.Data.Interfaces;
using Zenith.Models.DTOs;
using Zenith.Services.Interfaces;

namespace Zenith.Services.Services
{
    public class WorkItemService : IWorkItemService
    {
        private readonly IWorkItemRepository _workItemRepo;
        public WorkItemService(IWorkItemRepository repo) { _workItemRepo = repo; }
        public async Task UpdateWorkItemStateAsync(Guid workItemPublicId, Guid newStatePublicId, long userId)
        {
            await _workItemRepo.UpdateStateAsync(workItemPublicId, newStatePublicId, userId);
        }
        public async Task<CreateWorkItemResultDto> CreateWorkItemAsync(Guid projectPublicId, string title, long userId)
        {
            var (workItemPublicId, statePublicId) = await _workItemRepo.CreateAsync(projectPublicId, title, userId);
            return new CreateWorkItemResultDto(workItemPublicId, title, statePublicId);
        }
        public async Task<WorkItemDetailsDto?> GetWorkItemDetailsAsync(Guid publicId)
        {
            return await _workItemRepo.GetDetailsByPublicIdAsync(publicId);
        }
        public async Task UpdateWorkItemDetailsAsync(Guid publicId, UpdateWorkItemDetailsDto dto, long userId)
        {
            await _workItemRepo.UpdateDetailsAsync(publicId, dto.Title, dto.Description, dto.AssigneeUserPublicId, userId);
        }
    }
}