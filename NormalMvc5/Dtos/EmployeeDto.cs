using NormalMvc5.Models;

namespace NormalMvc5.Dtos
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string AadharNo { get; set; }
        public string Country { get; set; }
        public bool TermAccepted { get; set; } = false;
        public AddressDto Address { get; set; }
        public BankDetailsDto BankDetails { get; set; }
    }
}
