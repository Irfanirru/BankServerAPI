using Microsoft.VisualBasic;

namespace BankServer.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        public int UserId { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string AccountType { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int ActiveStatus { get; set; }
    }
}
