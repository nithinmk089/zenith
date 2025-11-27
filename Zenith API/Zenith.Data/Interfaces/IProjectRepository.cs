using Zenith.Models;
using Zenith.Models.DTOs;

namespace Zenith.Data.Interfaces
{
    public interface IProjectRepository
    {
        Task<IEnumerable<Project>> GetProjectsByUserIdAsync(long userId);
        Task<Guid> CreateProjectAsync(Project project, int templateId);
        Task<Project?> GetProjectByPublicIdAsync(Guid publicId, long userId);
        Task UpdateDetailsAsync(Guid publicId, string name, string? description, long userId);
        Task<IEnumerable<ProjectMemberDto>> GetProjectMembersAsync(Guid projectPublicId);
    }
}