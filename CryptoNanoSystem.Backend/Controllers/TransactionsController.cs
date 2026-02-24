using Microsoft.AspNetCore.Mvc;
using CryptoNanoSystem.Backend.Models;
using CryptoNanoSystem.Backend.Services;

namespace CryptoNanoSystem.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _service;

        public TransactionsController(ITransactionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var transactions = await _service.GetAllAsync();
            return Ok(transactions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tx = await _service.GetByIdAsync(id);
            if (tx == null) return NotFound();

            return Ok(tx);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Transaction newTx)
        {
            var result = await _service.CreateAsync(newTx);

            if (!result.Success)
                return BadRequest(result.Error);

            return CreatedAtAction(nameof(GetById),
                new { id = result.Data!.Id },
                result.Data);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Transaction updated)
        {
            var tx = await _service.UpdateAsync(id, updated);
            if (tx == null) return NotFound();

            return Ok(tx);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
