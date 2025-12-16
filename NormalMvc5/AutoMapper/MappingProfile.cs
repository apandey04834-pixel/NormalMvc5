using AutoMapper;
using NormalMvc5.Dtos;
using NormalMvc5.Models;

namespace NormalMvc5.AutoMapper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDto>().ReverseMap();
            CreateMap<Address, AddressDto>().ReverseMap();
            CreateMap<BankDetails, BankDetailsDto>().ReverseMap();
        }
    }
}
