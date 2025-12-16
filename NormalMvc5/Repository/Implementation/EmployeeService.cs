using AutoMapper;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using NormalMvc5.CustomException;
using NormalMvc5.DatabaseConnection;
using NormalMvc5.Dtos;
using NormalMvc5.Models;
using NormalMvc5.Repository.Services;

namespace NormalMvc5.Repository.Implementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly EmployeeDbContext _dbContext;
        private readonly IMapper _mapper;
        public EmployeeService(EmployeeDbContext dbContext,IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<EmployeeDto> DeleteEmployeeById(int id)
        {
            throw new NotImplementedException();
        }

        public  async Task<List<EmployeeDto>> GetAllUsers()
        {
            try
            {
                var employees = await _dbContext.EmployeeTbl.Include(x => x.Address).Include(x => x.BankDetails).ToListAsync();
                var dtos=_mapper.Map<List<EmployeeDto>>(employees);
                return dtos;
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public async Task<EmployeeDto> GetById(int id)
        {
            try
            {
                
                var employee=  await _dbContext.EmployeeTbl.Include(x=>x.Address).Include(x=>x.BankDetails).FirstOrDefaultAsync(x => x.Id == id);
                if (employee == null)
                {
                    throw new NotFoundException("User not found");
                }
                var dto=_mapper.Map<EmployeeDto>(employee);
                return dto;

            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public async Task<EmployeeDto> RegisterNewEmployee(EmployeeDto employeeDto)
        {
            try
            {
                if (employeeDto == null) 
                {
                    throw new ArgumentNullException("Data should not be null");
                }
                var data = await _dbContext.EmployeeTbl.FirstOrDefaultAsync(x=>x.Email==employeeDto.Email);
                if (data != null) 
                {
                    throw new UserExistException("User is Already Exist");
                }
                var employee = _mapper.Map<Employee>(employeeDto);
                await _dbContext.EmployeeTbl.AddAsync(employee);
                await _dbContext.SaveChangesAsync();
                var dto = _mapper.Map<EmployeeDto>(employee);
                return dto;
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public async Task<EmployeeDto> UpdateEmployee(EmployeeDto employeeDto)
        {
            try
            {
                var emp = await _dbContext.EmployeeTbl.Include(x=>x.Address).Include(x=>x.BankDetails).FirstOrDefaultAsync(x=>x.Id==employeeDto.Id);
                if (emp == null) 
                {
                    throw new ArgumentNullException("Data should not be null");
                    
                }
                _mapper.Map(employeeDto,emp);
                _dbContext.EmployeeTbl.Update(emp);
                await _dbContext.SaveChangesAsync();
                var Dto = _mapper.Map<EmployeeDto>(emp);
                return Dto;

            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }
    }
}
