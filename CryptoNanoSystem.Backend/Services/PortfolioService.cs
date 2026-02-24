using Microsoft.EntityFrameworkCore;
using CryptoNanoSystem.Backend.Data;
using CryptoNanoSystem.Backend.DTOs;
using System.Net.Http.Json;

namespace CryptoNanoSystem.Backend.Services
{
    public class PortfolioService : IPortfolioService
    {
        private readonly CryptoContext _context;
        private readonly HttpClient _http;

        public PortfolioService(CryptoContext context, HttpClient http)
        {
            _context = context;
            _http = http;
        }

        public async Task<object> GetPortfolioAsync()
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

                if (price == null) continue;

                decimal dineroActual = cantidad * price.bid;
                totalDinero += dineroActual;

                resultado.Add(new
                {
                    crypto = item.Crypto,
                    amount = cantidad,
                    money = dineroActual
                });
            }

            return new
            {
                assets = resultado,
                total = totalDinero
            };
        }
    }
}
