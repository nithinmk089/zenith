using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zenith.Data.Interfaces;
using Zenith.Models;
using Zenith.Models.DTOs;
using Zenith.Services.Interfaces;

namespace Zenith.Services.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<IEnumerable<ProjectDto>> GetProjectsForUserAsync(long userId)
        {
            var projects = await _projectRepository.GetProjectsByUserIdAsync(userId);

            return projects.Select(p => new ProjectDto(p.PublicId, p.Name, p.Description, p.CreatedOn));
        }
        public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto createProjectDto, long creatorUserId)
        {
            var project = new Project
            {
                Name = createProjectDto.Name,
                Description = createProjectDto.Description,
                OwnerUserId = creatorUserId,
                CreatedBy = creatorUserId,
                UpdatedBy = creatorUserId
            };

            var newPublicId = await _projectRepository.CreateProjectAsync(project, createProjectDto.TemplateId);

            return new ProjectDto(
                PublicId: newPublicId,
                Name: project.Name,
                Description: project.Description,
                CreatedOn: DateTime.UtcNow
            );
        }
        public async Task<ProjectDto?> GetProjectByPublicIdAsync(Guid publicId, long userId)
        {
            var project = await _projectRepository.GetProjectByPublicIdAsync(publicId, userId);
            if (project == null) return null;

            return new ProjectDto(project.PublicId, project.Name, project.Description, project.CreatedOn);
        }
        public async Task UpdateProjectDetailsAsync(Guid publicId, UpdateProjectDto dto, long userId)
        {
            await _projectRepository.UpdateDetailsAsync(publicId, dto.Name, dto.Description, userId);
        }
        public async Task<IEnumerable<ProjectMemberDto>> GetProjectMembersAsync(Guid projectPublicId)
        {
            return await _projectRepository.GetProjectMembersAsync(projectPublicId);
        }
    }
}