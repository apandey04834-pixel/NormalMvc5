using Microsoft.AspNetCore.Mvc;
using NormalMvc5.Dtos;
using NormalMvc5.Repository.Services;

namespace NormalMvc5.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        // Get:Index
        [HttpGet]
        public    async  Task<IActionResult> Index() 
        {
            var result = await _employeeService.GetAllUsers();
            return View(result);
        }
        // Get:Create
        [HttpGet]
        public  IActionResult Create() 
        {
            EmployeeDto emp = new EmployeeDto()
            {
                Address = new AddressDto(),
                BankDetails = new BankDetailsDto()
            };
            ViewBag.Countries = new List<string>() { "India","USA","Australia","UK","London"};
            ViewBag.BankName = new List<string>() { "SBI","UBI","PNB","RBI","AxisBank"};
            return View(emp);
        }
        // Post:Create
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeDto employeeDto) 
        {
            var result = await _employeeService.RegisterNewEmployee(employeeDto);
            ViewBag.Countries = new List<string>() { "India", "USA", "Australia", "UK", "London" };
            ViewBag.BankName = new List<string>() { "SBI", "UBI", "PNB", "RBI", "AxisBank" };
            return RedirectToAction(nameof(Index));
        }
        //Get:Details
        [HttpGet]
        public async Task<IActionResult> Details(int id) 
        {
          var result= await _employeeService.GetById(id);
            return View(result);
        }
        // Get:Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _employeeService.GetById(id);
            ViewBag.Countries = new List<string> { "India", "USA", "UK", "Australia" };
            ViewBag.BankName = new List<string>() { "SBI", "UBI", "PNB", "RBI", "AxisBank" };
            return View("Create",result);
        }
        // Post:Edit 
        [HttpPost]
        public async Task<IActionResult> Edit(EmployeeDto employeeDto) 
        {
            var result = await _employeeService.UpdateEmployee(employeeDto);
            ViewBag.Countries = new List<string> { "India", "USA", "UK", "Australia" };
            ViewBag.BankName = new List<string>() { "SBI", "UBI", "PNB", "RBI", "AxisBank" };
            return RedirectToAction(nameof(Index));
        }

    }
}
