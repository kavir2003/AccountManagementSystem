using System.ComponentModel.DataAnnotations;

namespace AccountManagementAPI.Models
{
    public class Person
    {
        public int Id { get; set; }

        [Required]
        public string IdNumber { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string Surname { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public List<Account> Accounts { get; set; } = new();
    }
}