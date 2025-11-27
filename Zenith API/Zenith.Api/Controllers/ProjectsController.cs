using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using Zenith.Models.DTOs;
using Zenith.Services.Interfaces;

namespace Zenith.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserProjects()
        {
            var userIdString = User.FindFirstValue("userId");
            if (string.IsNullOrEmpty(userIdString) || !long.TryParse(userIdString, out long userId))
            {
                return Unauthorized();
            }

            var projects = await _projectService.GetProjectsForUserAsync(userId);
            return Ok(projects);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectDto createProjectDto)
        {
            var userIdString = User.FindFirstValue("userId");
            if (string.IsNullOrEmpty(userIdString) || !long.TryParse(userIdString, out long userId))
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var newProject = await _projectService.CreateProjectAsync(createProjectDto, userId);

            return CreatedAtAction(nameof(GetUserProjects), new { id = newProject.PublicId }, newProject);
        }

        [HttpGet("{id:guid}")] 
        public async Task<IActionResult> GetProjectById(Guid id)
        {
            var userIdString = User.FindFirstValue("userId");
            if (!long.TryParse(userIdString, out long userId)) return Unauthorized();

            var project = await _projectService.GetProjectByPublicIdAsync(id, userId);

            if (project == null)
            {
                return NotFound();
            }

            return Ok(project);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateDetails(Guid id, [FromBody] UpdateProjectDto dto)
        {
            var userIdString = User.FindFirstValue("userId");
            if (!long.TryParse(userIdString, out long userId)) return Unauthorized();

            await _projectService.UpdateProjectDetailsAsync(id, dto, userId);
            return NoContent();
        }
        [HttpGet("{id:guid}/members")]
        public async Task<IActionResult> GetProjectMembers(Guid id)
        {
            var members = await _projectService.GetProjectMembersAsync(id);
            return Ok(members);
        }
    }
}