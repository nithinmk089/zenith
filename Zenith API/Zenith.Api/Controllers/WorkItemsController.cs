using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Zenith.Models.DTOs;
using Zenith.Services.Interfaces;

namespace Zenith.Api.Controllers
{
    [ApiController]
    [Route("api/workitems")]
    [Authorize]
    public class WorkItemsController : ControllerBase
    {
        private readonly IWorkItemService _workItemService;

        public WorkItemsController(IWorkItemService workItemService)
        {
            _workItemService = workItemService;
        }

        // POST /api/workitems?projectPublicId={guid}
        [HttpPost]
        public async Task<IActionResult> Create([FromQuery] Guid projectPublicId, [FromBody] CreateWorkItemDto dto)
        {
            var userIdString = User.FindFirstValue("userId");
            if (!long.TryParse(userIdString, out long userId)) return Unauthorized();

            var result = await _workItemService.CreateWorkItemAsync(projectPublicId, dto.Title, userId);
            return StatusCode(201, result);
        }

        // GET /api/workitems/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetDetails(Guid id)
        {
            var workItem = await _workItemService.GetWorkItemDetailsAsync(id);
            if (workItem == null)
            {
                return NotFound();
            }
            return Ok(workItem);
        }

        // PUT /api/workitems/{id}/state
        [HttpPut("{id:guid}/state")]
        public async Task<IActionResult> UpdateState(Guid id, [FromBody] UpdateWorkItemStateDto dto)
        {
            var userIdString = User.FindFirstValue("userId");
            if (!long.TryParse(userIdString, out long userId)) return Unauthorized();

            await _workItemService.UpdateWorkItemStateAsync(id, dto.NewStatePublicId, userId);
            return NoContent();
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateDetails(Guid id, [FromBody] UpdateWorkItemDetailsDto dto)
        {
            var userIdString = User.FindFirstValue("userId");
            if (!long.TryParse(userIdString, out long userId)) return Unauthorized();
            await _workItemService.UpdateWorkItemDetailsAsync(id, dto, userId);
            return NoContent();
        }
    }
}