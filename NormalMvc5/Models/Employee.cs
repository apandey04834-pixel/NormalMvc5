using System.ComponentModel.DataAnnotations;

namespace NormalMvc5.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; } 
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string AadharNo { get; set; }
        public string Country { get; set; }
        public bool TermAccepted { get; set; } = true;
        public Address Address { get; set; }
        public BankDetails BankDetails { get; set; }
        
    }
}
