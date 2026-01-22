using IaraSystem.Api.Data;
using IaraSystem.Api.Data.Entities;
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
                .Include(i => i.Ticket)
                .OrderByDescending(i => i.InspectionDate)
                .ToListAsync();
            return Ok(inspections);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var inspection = await _context.Inspections
                .Include(i => i.Ship)
                .Include(i => i.Ticket)
                .FirstOrDefaultAsync(i => i.Id == id);
            
            if (inspection == null) return NotFound();
            return Ok(inspection);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Inspection inspection)
        {
            inspection.InspectionDate = DateTime.Now;
            _context.Inspections.Add(inspection);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = inspection.Id }, inspection);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Inspection inspection)
        {
            var existing = await _context.Inspections.FindAsync(id);
            if (existing == null) return NotFound();

            existing.ShipId = inspection.ShipId;
            existing.TicketId = inspection.TicketId;
            existing.InspectorName = inspection.InspectorName;
            existing.InspectionType = inspection.InspectionType;
            existing.Location = inspection.Location;
            existing.IsViolating = inspection.IsViolating;
            existing.ViolationDescription = inspection.ViolationDescription;
            existing.ActNumber = inspection.ActNumber;
            existing.FineAmount = inspection.FineAmount;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpGet("by-type/{type}")]
        public async Task<IActionResult> GetByType(string type)
        {
            var inspections = await _context.Inspections
                .Include(i => i.Ship)
                .Include(i => i.Ticket)
                .Where(i => i.InspectionType == type)
                .OrderByDescending(i => i.InspectionDate)
                .ToListAsync();
            return Ok(inspections);
        }
    }
}
