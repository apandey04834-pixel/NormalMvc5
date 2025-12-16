using Microsoft.EntityFrameworkCore;
using NormalMvc5.Models;

namespace NormalMvc5.DatabaseConnection
{
    public class EmployeeDbContext:DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options) { }
        public DbSet<Employee> EmployeeTbl { get; set; }
        public DbSet<Address>AddressTbl { get; set; }
        public DbSet<BankDetails> BankDetailsTbl { get; set; }
        
    }
}
