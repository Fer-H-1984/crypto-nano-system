using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CryptoNanoSystem.Backend.Data;
using CryptoNanoSystem.Backend.Models;
using System.Net.Http.Json;
using CryptoNanoSystem.Backend.DTOs;

namespace CryptoNanoSystem.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly CryptoContext _context;
        private readonly HttpClient _http;

        public TransactionsController(CryptoContext context)
        {
            _context = context;
            _http = new HttpClient();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var transactions = await _context.Transactions
                .OrderByDescending(x => x.Datetime)
                .ToListAsync();

            return Ok(transactions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tx = await _context.Transactions.FindAsync(id);
            if (tx == null) return NotFound();

            return Ok(tx);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Transaction newTx)
        {
            // Normalización
            newTx.Action = (newTx.Action ?? "").Trim().ToLower();
            newTx.CryptoCode = (newTx.CryptoCode ?? "").Trim().ToLower();

            if (newTx.CryptoAmount <= 0)
                return BadRequest("La cantidad debe ser mayor a 0.");

            if (newTx.Action != "purchase" && newTx.Action != "sale")
                return BadRequest("Action debe ser 'purchase' o 'sale'.");

            // Validación para ventas
            if (newTx.Action == "sale")
            {
                var totalComprado = await _context.Transactions
                    .Where(t => t.CryptoCode == newTx.CryptoCode && t.Action == "purchase")
                    .SumAsync(t => (decimal?)t.CryptoAmount) ?? 0;

                var totalVendido = await _context.Transactions
                    .Where(t => t.CryptoCode == newTx.CryptoCode && t.Action == "sale")
                    .SumAsync(t => (decimal?)t.CryptoAmount) ?? 0;

                var disponible = totalComprado - totalVendido;

                if (newTx.CryptoAmount > disponible)
                    return BadRequest($"No tenés suficiente {newTx.CryptoCode}. Disponible: {disponible}");
            }

            // Obtener precio actual
            string url = $"https://criptoya.com/api/satoshitango/{newTx.CryptoCode}/ars";
            var priceResponse = await _http.GetFromJsonAsync<CryptoPriceResponse>(url);

            if (priceResponse == null)
                return BadRequest("No se pudo obtener el precio desde CriptoYa.");

            decimal price = priceResponse.bid;

            // Calcular dinero
            newTx.Money = newTx.CryptoAmount * price;

            // Guardar
            _context.Transactions.Add(newTx);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newTx.Id }, newTx);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Transaction updated)
        {
            var tx = await _context.Transactions.FindAsync(id);
            if (tx == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(updated.Action))
                tx.Action = updated.Action.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(updated.CryptoCode))
                tx.CryptoCode = updated.CryptoCode.Trim().ToLower();

            tx.CryptoAmount = updated.CryptoAmount != 0 ? updated.CryptoAmount : tx.CryptoAmount;
            tx.Money = updated.Money != 0 ? updated.Money : tx.Money;

            if (updated.Datetime != default)
                tx.Datetime = updated.Datetime;

            await _context.SaveChangesAsync();
            return Ok(tx);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tx = await _context.Transactions.FindAsync(id);
            if (tx == null) return NotFound();

            _context.Transactions.Remove(tx);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
