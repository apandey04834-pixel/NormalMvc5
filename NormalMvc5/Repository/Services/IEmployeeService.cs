using NormalMvc5.Dtos;

namespace NormalMvc5.Repository.Services
{
    public interface IEmployeeService
    {
        Task<EmployeeDto> RegisterNewEmployee(EmployeeDto employeeDto);
        Task<List<EmployeeDto>> GetAllUsers();
        Task<EmployeeDto> GetById(int id);
        Task<EmployeeDto> DeleteEmployeeById(int id);
        Task<EmployeeDto> UpdateEmployee(EmployeeDto employeeDto);
    }
}
