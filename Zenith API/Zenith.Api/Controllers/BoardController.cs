using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Zenith.Services.Interfaces;

namespace Zenith.Api.Controllers
{
    [ApiController]
    [Route("api/projects/{projectPublicId:guid}/board")]
    [Authorize]
    public class BoardController : ControllerBase
    {
        private readonly IBoardService _boardService;

        public BoardController(IBoardService boardService)
        {
            _boardService = boardService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBoard(Guid projectPublicId)
        {
            var userIdString = User.FindFirstValue("userId");
            if (!long.TryParse(userIdString, out long userId)) return Unauthorized();

            var board = await _boardService.GetBoardAsync(projectPublicId, userId);

            if (board == null) return NotFound();

            return Ok(board);
        }
    }
}