using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace QuanLyPhongTro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthCheckController : ControllerBase
    {
        private readonly ILogger<HealthCheckController> _logger;
        private readonly HealthCheckService _healthCheckService;

        public HealthCheckController(ILogger<HealthCheckController> logger, HealthCheckService healthCheckService)
        {
            _logger = logger;
            _healthCheckService = healthCheckService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var healthReport = await _healthCheckService.CheckHealthAsync();
            
            _logger.LogInformation("Health check executed at: {time}", DateTime.UtcNow);
            
            return healthReport.Status == HealthStatus.Healthy 
                ? Ok(new { status = "Healthy", timestamp = DateTime.UtcNow })
                : StatusCode(500, new { 
                    status = "Unhealthy", 
                    timestamp = DateTime.UtcNow,
                    details = healthReport.Entries.Select(e => new {
                        name = e.Key,
                        status = e.Value.Status.ToString(),
                        description = e.Value.Description,
                        exception = e.Value.Exception?.Message
                    })
                });
        }
    }
}
