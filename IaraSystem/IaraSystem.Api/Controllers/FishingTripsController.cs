using IaraSystem.Api.Data.Entities;
using IaraSystem.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IaraSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FishingTripsController : ControllerBase
    {
        private readonly IFishingTripService _service;

        public FishingTripsController(IFishingTripService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var trips = await _service.GetAllTripsAsync();
            return Ok(trips);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var trip = await _service.GetTripByIdAsync(id);
            if (trip == null) return NotFound();
            return Ok(trip);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FishingTrip trip)
        {
            var created = await _service.CreateTripAsync(trip);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] FishingTrip trip)
        {
            var updated = await _service.UpdateTripAsync(id, trip);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpPost("{id}/complete")]
        public async Task<IActionResult> Complete(int id)
        {
            var completed = await _service.CompleteTripAsync(id);
            if (completed == null) return NotFound();
            return Ok(completed);
        }

        [HttpPost("{id}/catch")]
        public async Task<IActionResult> AddCatch(int id, [FromBody] CatchEntry catchEntry)
        {
            try
            {
                var added = await _service.AddCatchEntryAsync(id, catchEntry);
                return Ok(added);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
