using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountManagementAPI.Models
{
    public class TransactionRecord
    {
        public int Id { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }

        public DateTime CaptureDate { get; set; }

        [Required]
        public string TransactionType { get; set; } = string.Empty;
        // Debit or Credit

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public string Description { get; set; } = string.Empty;

        public int AccountId { get; set; }

        public Account? Account { get; set; }
    }
}