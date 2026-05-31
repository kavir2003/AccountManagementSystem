using AccountManagementAPI.Data;
using AccountManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccountManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransactionsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransaction(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);

            if (transaction == null)
                return NotFound();

            return Ok(transaction);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction(TransactionRecord transaction)
        {
            var account = await _context.Accounts.FindAsync(transaction.AccountId);

            if (account == null)
                return BadRequest("Account must exist before creating a transaction.");

            if (account.AccountStatusId == 2)
                return BadRequest("Transactions cannot be posted to a closed account.");

            if (transaction.TransactionDate.Date > DateTime.Today)
                return BadRequest("Transaction date cannot be in the future.");

            if (transaction.Amount == 0)
                return BadRequest("Transaction amount cannot be zero.");

            transaction.CaptureDate = DateTime.Now;

            if (transaction.TransactionType == "Debit")
            {
                account.OutstandingBalance += transaction.Amount;
            }
            else if (transaction.TransactionType == "Credit")
            {
                account.OutstandingBalance -= transaction.Amount;
            }
            else
            {
                return BadRequest("Transaction type must be Debit or Credit.");
            }

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return Ok(transaction);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(int id, TransactionRecord updatedTransaction)
        {
            var transaction = await _context.Transactions.FindAsync(id);

            if (transaction == null)
                return NotFound();

            var account = await _context.Accounts.FindAsync(transaction.AccountId);

            if (account == null)
                return BadRequest("Account not found.");

            if (account.AccountStatusId == 2)
                return BadRequest("Transactions cannot be edited on a closed account.");

            if (updatedTransaction.TransactionDate.Date > DateTime.Today)
                return BadRequest("Transaction date cannot be in the future.");

            if (updatedTransaction.Amount == 0)
                return BadRequest("Transaction amount cannot be zero.");

            if (transaction.TransactionType == "Debit")
            {
                account.OutstandingBalance -= transaction.Amount;
            }
            else
            {
                account.OutstandingBalance += transaction.Amount;
            }

            transaction.TransactionDate = updatedTransaction.TransactionDate;
            transaction.TransactionType = updatedTransaction.TransactionType;
            transaction.Amount = updatedTransaction.Amount;
            transaction.Description = updatedTransaction.Description;
            transaction.CaptureDate = DateTime.Now;

            if (transaction.TransactionType == "Debit")
            {
                account.OutstandingBalance += transaction.Amount;
            }
            else
            {
                account.OutstandingBalance -= transaction.Amount;
            }

            await _context.SaveChangesAsync();

            return Ok(transaction);
        }
    }
}