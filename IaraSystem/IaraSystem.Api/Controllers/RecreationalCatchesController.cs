using IaraSystem.Api.Data;
using IaraSystem.Api.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IaraSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecreationalCatchesController : ControllerBase
    {
        private readonly IaraContext _context;

        public RecreationalCatchesController(IaraContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var catches = await _context.RecCatches
                .Include(c => c.Ticket)
                    .ThenInclude(t => t.Person)
                .OrderByDescending(c => c.Date)
                .ToListAsync();
            return Ok(catches);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RecCatch recCatch)
        {
            recCatch.Date = DateTime.Now;
            _context.RecCatches.Add(recCatch);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = recCatch.Id }, recCatch);
        }

        [HttpGet("my/{ticketId}")]
        public async Task<IActionResult> GetMyCatches(int ticketId)
        {
            var catches = await _context.RecCatches
                .Where(c => c.TicketId == ticketId)
                .OrderByDescending(c => c.Date)
                .ToListAsync();
            return Ok(catches);
        }
    }
}
