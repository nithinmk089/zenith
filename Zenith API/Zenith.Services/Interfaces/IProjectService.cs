using System.Collections.Generic;
using System.Threading.Tasks;
using Zenith.Models.DTOs;

namespace Zenith.Services.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectDto>> GetProjectsForUserAsync(long userId);
        Task<ProjectDto> CreateProjectAsync(CreateProjectDto createProjectDto, long creatorUserId);
        Task<ProjectDto?> GetProjectByPublicIdAsync(Guid publicId, long userId);
        Task UpdateProjectDetailsAsync(Guid publicId, UpdateProjectDto dto, long userId);
        Task<IEnumerable<ProjectMemberDto>> GetProjectMembersAsync(Guid projectPublicId);
    }
}