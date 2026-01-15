using IaraSystem.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IaraSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _service;

        public ReportsController(IReportService service)
        {
            _service = service;
        }

        [HttpGet("top-fishermen")]
        public async Task<IActionResult> GetTopFishermen([FromQuery] int count = 10)
        {
            return Ok(await _service.GetTopRecreationalFishermenAsync(count));
        }

        [HttpGet("ship-stats")]
        public async Task<IActionResult> GetShipStats()
        {
            return Ok(await _service.GetShipStatisticsAsync());
        }

        [HttpGet("carbon-footprint")]
        public async Task<IActionResult> GetCarbonFootprint()
        {
            return Ok(await _service.GetCarbonFootprintAsync());
        }
    }
}
