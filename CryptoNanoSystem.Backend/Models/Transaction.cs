
namespace CryptoNanoSystem.Backend.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string CryptoCode { get; set; }
        public string Action { get; set; } // purchase | sale
        public decimal CryptoAmount { get; set; }
        public decimal Money { get; set; }
        public DateTime Datetime { get; set; }
    }
}

