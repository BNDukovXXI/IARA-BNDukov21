using IaraSystem.Api.Data.Entities;
using IaraSystem.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IaraSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermitsController : ControllerBase
    {
        private readonly IPermitService _service;

        public PermitsController(IPermitService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var permits = await _service.GetAllPermitsAsync();
            return Ok(permits);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var permit = await _service.GetPermitByIdAsync(id);
            if (permit == null) return NotFound();
            return Ok(permit);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Permit permit)
        {
            var created = await _service.CreatePermitAsync(permit);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Permit permit)
        {
            var updated = await _service.UpdatePermitAsync(id, permit);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeletePermitAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        // Справка 1: Изтичащи разрешителни
        [HttpGet("expiring")]
        public async Task<IActionResult> GetExpiring([FromQuery] int daysAhead = 30)
        {
            var expiring = await _service.GetExpiringPermitsAsync(daysAhead);
            return Ok(expiring);
        }

        [HttpPost("{id}/suspend")]
        public async Task<IActionResult> Suspend(int id, [FromBody] SuspendRequest request)
        {
            var suspended = await _service.SuspendPermitAsync(id, request.Reason);
            if (suspended == null) return NotFound();
            return Ok(suspended);
        }

        [HttpGet("{id}/validate")]
        public async Task<IActionResult> Validate(int id)
        {
            var isValid = await _service.ValidatePermitAsync(id);
            return Ok(new { isValid });
        }
    }

    public class SuspendRequest
    {
        public required string Reason { get; set; }
    }
}
