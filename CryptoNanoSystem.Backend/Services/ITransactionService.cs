using CryptoNanoSystem.Backend.Models;

public interface ITransactionService
{
    Task<List<Transaction>> GetAllAsync();
    Task<Transaction?> GetByIdAsync(int id);
    Task<(bool Success, string? Error, Transaction? Data)> CreateAsync(Transaction newTx);
    Task<Transaction?> UpdateAsync(int id, Transaction updated);
    Task<bool> DeleteAsync(int id);
}
