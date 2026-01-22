using IaraSystem.Api.Data.Entities;
using IaraSystem.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IaraSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _service;

        public TicketsController(ITicketService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tickets = await _service.GetAllTicketsAsync();
            return Ok(tickets);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ticket = await _service.GetTicketByIdAsync(id);
            if (ticket == null) return NotFound();
            return Ok(ticket);
        }

        [HttpPost]
        public async Task<IActionResult> Purchase([FromBody] Ticket ticket)
        {
            var purchased = await _service.PurchaseTicketAsync(ticket);
            return CreatedAtAction(nameof(GetById), new { id = purchased.Id }, purchased);
        }

        [HttpGet("{id}/validate")]
        public async Task<IActionResult> Validate(int id)
        {
            var isValid = await _service.ValidateTicketAsync(id);
            return Ok(new { isValid });
        }

        [HttpGet("calculate-price")]
        public async Task<IActionResult> CalculatePrice([FromQuery] string ageCategory, [FromQuery] int validityDays)
        {
            var price = await _service.CalculateTicketPriceAsync(ageCategory, validityDays);
            return Ok(new { price });
        }
    }
}
