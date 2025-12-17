
using Microsoft.EntityFrameworkCore;
using CryptoNanoSystem.Backend.Models;

namespace CryptoNanoSystem.Backend.Data
{
    public class CryptoContext : DbContext
    {
        public CryptoContext(DbContextOptions<CryptoContext> options) : base(options) { }

        public DbSet<Transaction> Transactions { get; set; }
    }
}
