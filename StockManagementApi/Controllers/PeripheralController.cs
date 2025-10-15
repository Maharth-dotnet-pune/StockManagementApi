using Microsoft.AspNetCore.Mvc;
using StockManagementApi.Interfaces;
using StockManagementApi.Models;

namespace StockManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeripheralsController : ControllerBase
    {
        private readonly IPeripheralService _service;

        public PeripheralsController(IPeripheralService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Peripheral>>> GetAll()
        {
            var peripherals = await _service.GetAllAsync();
            return Ok(peripherals);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Peripheral>> GetById(int id)
        {
            var peripheral = await _service.GetByIdAsync(id);
            if (peripheral == null) return NotFound();
            return Ok(peripheral);
        }

        [HttpPost]
        public async Task<ActionResult<Peripheral>> Create(Peripheral peripheral)
        {
           

            var created = await _service.CreateAsync(peripheral);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Peripheral peripheral)
        {
            if (id != peripheral.Id)
                return BadRequest("ID mismatch");

            var success = await _service.UpdateAsync(id, peripheral);
            if (!success) return NotFound();
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
