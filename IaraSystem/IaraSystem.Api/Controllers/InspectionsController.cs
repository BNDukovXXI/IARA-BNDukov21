using IaraSystem.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IaraSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InspectionsController : ControllerBase
    {
        private readonly IaraContext _context;

        public InspectionsController(IaraContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var inspections = await _context.Inspections
                .Include(i => i.Ship)
                .OrderByDescending(i => i.InspectionDate)
                .ToListAsync();
            return Ok(inspections);
        }
    }
}
