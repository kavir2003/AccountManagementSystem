using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountManagementAPI.Models
{
    public class Account
    {
        public int Id { get; set; }

        [Required]
        public string AccountNumber { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal OutstandingBalance { get; set; }

        public int PersonId { get; set; }

        public Person? Person { get; set; }

        public int AccountStatusId { get; set; }

        public AccountStatus? AccountStatus { get; set; }

        public List<TransactionRecord> Transactions { get; set; } = new();
    }
}