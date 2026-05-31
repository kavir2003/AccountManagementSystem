using AccountManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AccountManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Person> Persons => Set<Person>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<AccountStatus> AccountStatuses => Set<AccountStatus>();
        public DbSet<TransactionRecord> Transactions => Set<TransactionRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Person>()
                .HasIndex(p => p.IdNumber)
                .IsUnique();

            modelBuilder.Entity<Account>()
                .HasIndex(a => a.AccountNumber)
                .IsUnique();

            modelBuilder.Entity<AccountStatus>().HasData(
                new AccountStatus { Id = 1, Name = "Open" },
                new AccountStatus { Id = 2, Name = "Closed" }
            );

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Password = "admin123" }
            );

            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 1,
                    IdNumber = "9001015009087",
                    FirstName = "John",
                    Surname = "Doe",
                    Email = "john@example.com",
                    PhoneNumber = "0821234567"
                },
                new Person
                {
                    Id = 2,
                    IdNumber = "9502025009088",
                    FirstName = "Jane",
                    Surname = "Smith",
                    Email = "jane@example.com",
                    PhoneNumber = "0831234567"
                }
            );

            modelBuilder.Entity<Account>().HasData(
                new Account
                {
                    Id = 1,
                    AccountNumber = "ACC1001",
                    PersonId = 1,
                    OutstandingBalance = 0,
                    AccountStatusId = 1
                },
                new Account
                {
                    Id = 2,
                    AccountNumber = "ACC1002",
                    PersonId = 2,
                    OutstandingBalance = 0,
                    AccountStatusId = 1
                }
            );
        }
    }
}