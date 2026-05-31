using AccountManagementAPI.Data;
using AccountManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccountManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PersonsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPersons(string? search, int page = 1)
        {
            int pageSize = 10;

            var query = _context.Persons
                .Include(p => p.Accounts)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.IdNumber.Contains(search) ||
                    p.Surname.Contains(search) ||
                    p.Accounts.Any(a => a.AccountNumber.Contains(search)));
            }

            var totalRecords = await query.CountAsync();

            var persons = await query
                .OrderBy(p => p.Surname)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                data = persons,
                totalRecords,
                page,
                pageSize
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPerson(int id)
        {
            var person = await _context.Persons
                .Include(p => p.Accounts)
                .ThenInclude(a => a.AccountStatus)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (person == null)
                return NotFound();

            return Ok(person);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePerson(Person person)
        {
            bool idExists = await _context.Persons.AnyAsync(p => p.IdNumber == person.IdNumber);

            if (idExists)
                return BadRequest("A person with this ID Number already exists.");

            _context.Persons.Add(person);
            await _context.SaveChangesAsync();

            return Ok(person);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePerson(int id, Person updatedPerson)
        {
            var person = await _context.Persons.FindAsync(id);

            if (person == null)
                return NotFound();

            bool duplicateId = await _context.Persons
                .AnyAsync(p => p.IdNumber == updatedPerson.IdNumber && p.Id != id);

            if (duplicateId)
                return BadRequest("A person with this ID Number already exists.");

            person.IdNumber = updatedPerson.IdNumber;
            person.FirstName = updatedPerson.FirstName;
            person.Surname = updatedPerson.Surname;
            person.Email = updatedPerson.Email;
            person.PhoneNumber = updatedPerson.PhoneNumber;

            await _context.SaveChangesAsync();

            return Ok(person);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePerson(int id)
        {
            var person = await _context.Persons
                .Include(p => p.Accounts)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (person == null)
                return NotFound("Person not found.");

            bool hasOpenAccounts = person.Accounts.Any(a => a.AccountStatusId == 1);

            if (hasOpenAccounts)
                return BadRequest("You cannot delete this person because they have active/open accounts. Please close all accounts before deleting this person.");

            _context.Persons.Remove(person);
            await _context.SaveChangesAsync();

            return Ok("Person deleted successfully.");
        }
    }
}