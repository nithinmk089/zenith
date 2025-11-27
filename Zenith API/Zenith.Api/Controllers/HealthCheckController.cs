using Microsoft.AspNetCore.Mvc;
using Zenith.Services.Interfaces;

namespace Zenith.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthCheckController : ControllerBase
    {
        private readonly IHealthCheckService _healthCheckService;

        public HealthCheckController(IHealthCheckService healthCheckService)
        {
            _healthCheckService = healthCheckService;
        }

        [HttpGet]
        public async Task<IActionResult> GetHealth()
        {
            var status = await _healthCheckService.CheckHealthAsync();
            return Ok(new { Status = status });
        }
    }
}