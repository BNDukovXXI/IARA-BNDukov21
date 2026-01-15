using IaraSystem.Api.Data.Entities;
using IaraSystem.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IaraSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShipsController : ControllerBase
    {
        private readonly IShipService _service;

        public ShipsController(IShipService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllShipsAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ship = await _service.GetShipByIdAsync(id);
            if (ship == null) return NotFound();
            return Ok(ship);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Ship ship)
        {
            var created = await _service.CreateShipAsync(ship);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("expiring")]
        public async Task<IActionResult> GetExpiring(int days = 30)
        {
            return Ok(await _service.GetShipsWithExpiringPermitsAsync(days));
        }
    }
}
