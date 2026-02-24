using Microsoft.EntityFrameworkCore;
using CryptoNanoSystem.Backend.Data;
using CryptoNanoSystem.Backend.Models;
using CryptoNanoSystem.Backend.DTOs;
using System.Net.Http.Json;

namespace CryptoNanoSystem.Backend.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly CryptoContext _context;
        private readonly HttpClient _http;

        public TransactionService(CryptoContext context, HttpClient http)
        {
            _context = context;
            _http = http;
        }

        //Dame todas las transacciones, de forma asíncrona
        public async Task<List<Transaction>> GetAllAsync()
        {
            return await _context.Transactions
                .OrderByDescending(x => x.Datetime)
                .ToListAsync();
        }

        //Buscá una transacción por ID; si no existe, devolveme null//
        public async Task<Transaction?> GetByIdAsync(int id)
        {
            return await _context.Transactions.FindAsync(id);
        }

        //Intentá crear esta transacción y devolveme si salió bien, qué error hubo (si lo hubo)
        //y los datos finales de la transacción
        public async Task<(bool Success, string? Error, Transaction? Data)> CreateAsync(Transaction newTx)
        {
            newTx.Action = (newTx.Action ?? "").Trim().ToLower();
            newTx.CryptoCode = (newTx.CryptoCode ?? "").Trim().ToLower();

            if (newTx.CryptoAmount <= 0)
                return (false, "Cantidad inválida.", null);

            if (newTx.Action != "purchase" && newTx.Action != "sale")
                return (false, "Action inválida.", null);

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
                    return (false, $"Saldo insuficiente. Disponible: {disponible}", null);
            }

            string url = $"https://criptoya.com/api/satoshitango/{newTx.CryptoCode}/ars";
            var priceResponse = await _http.GetFromJsonAsync<CryptoPriceResponse>(url);

            if (priceResponse == null)
                return (false, "No se pudo obtener precio.", null);

            newTx.Money = newTx.CryptoAmount * priceResponse.bid;

            _context.Transactions.Add(newTx);
            await _context.SaveChangesAsync();

            return (true, null, newTx);
        }

        //Actualizá la transacción con este ID usando estos datos
        //y devolveme la versión actualizada
        public async Task<Transaction?> UpdateAsync(int id, Transaction updated)
        {
            var tx = await _context.Transactions.FindAsync(id);
            if (tx == null) return null;

            tx.Action = updated.Action ?? tx.Action;
            tx.CryptoCode = updated.CryptoCode ?? tx.CryptoCode;
            tx.CryptoAmount = updated.CryptoAmount != 0 ? updated.CryptoAmount : tx.CryptoAmount;

            await _context.SaveChangesAsync();
            return tx;
        }

        //Borrá la transacción con este ID y decime si se pudo borrar o no
        public async Task<bool> DeleteAsync(int id)
        {
            var tx = await _context.Transactions.FindAsync(id);
            if (tx == null) return false;

            _context.Transactions.Remove(tx);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
