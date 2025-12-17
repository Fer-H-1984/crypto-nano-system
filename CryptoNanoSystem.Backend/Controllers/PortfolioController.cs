using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CryptoNanoSystem.Backend.Data;
using CryptoNanoSystem.Backend.DTOs;

namespace CryptoNanoSystem.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly CryptoContext _context;
        private readonly HttpClient _http;

        public PortfolioController(CryptoContext context)
        {
            _context = context;
            _http = new HttpClient();
        }

        [HttpGet]
        public async Task<IActionResult> GetPortfolio()
        {
            var resumen = await _context.Transactions
                .GroupBy(t => t.CryptoCode)
                .Select(g => new
                {
                    Crypto = g.Key,
                    Comprado = g.Where(x => x.Action == "purchase").Sum(x => x.CryptoAmount),
                    Vendido = g.Where(x => x.Action == "sale").Sum(x => x.CryptoAmount)
                })
                .ToListAsync();

            var resultado = new List<object>();
            decimal totalDinero = 0;

            foreach (var item in resumen)
            {
                decimal cantidad = item.Comprado - item.Vendido;

                if (cantidad <= 0)
                    continue;

                string url = $"https://criptoya.com/api/satoshitango/{item.Crypto}/ars";
                var price = await _http.GetFromJsonAsync<CryptoPriceResponse>(url);

                decimal precioActual = price.bid;
                decimal dineroActual = cantidad * precioActual;
                totalDinero += dineroActual;

                resultado.Add(new
                {
                    crypto = item.Crypto,
                    amount = cantidad,
                    money = dineroActual
                });
            }

            resultado.Add(new { total = totalDinero });

            return Ok(resultado);
        }
    }
}
