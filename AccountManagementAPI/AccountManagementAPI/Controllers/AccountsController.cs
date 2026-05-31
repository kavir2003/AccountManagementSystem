using AccountManagementAPI.Data;
using AccountManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccountManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AccountsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccount(int id)
        {
            var account = await _context.Accounts
                .Include(a => a.AccountStatus)
                .Include(a => a.Transactions)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (account == null)
                return NotFound();

            return Ok(account);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount(Account account)
        {
            bool personExists = await _context.Persons.AnyAsync(p => p.Id == account.PersonId);

            if (!personExists)
                return BadRequest("Person must exist before creating an account.");

            bool accountExists = await _context.Accounts.AnyAsync(a => a.AccountNumber == account.AccountNumber);

            if (accountExists)
                return BadRequest("Account number already exists.");

            account.OutstandingBalance = 0;
            account.AccountStatusId = 1;

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return Ok(account);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAccount(int id, Account updatedAccount)
        {
            var account = await _context.Accounts.FindAsync(id);

            if (account == null)
                return NotFound();

            bool duplicateAccount = await _context.Accounts
                .AnyAsync(a => a.AccountNumber == updatedAccount.AccountNumber && a.Id != id);

            if (duplicateAccount)
                return BadRequest("Account number already exists.");

            account.AccountNumber = updatedAccount.AccountNumber;

            await _context.SaveChangesAsync();

            return Ok(account);
        }

        [HttpPut("{id}/status/{statusId}")]
        public async Task<IActionResult> ChangeAccountStatus(int id, int statusId)
        {
            var account = await _context.Accounts.FindAsync(id);

            if (account == null)
                return NotFound();

            if (statusId == 2 && account.OutstandingBalance != 0)
                return BadRequest("You cannot close an account with a non-zero balance.");

            account.AccountStatusId = statusId;
            await _context.SaveChangesAsync();

            return Ok(account);
        }
    }
}