using API.Extentions;
using Application;
using Application.DTO;
using Application.Interfaces.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IEmployeeService employeeService) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllEmployeesAsync()
        {
            var employees =  await employeeService.GetAllEmployeesAsync();
            return BaseResponse<IEnumerable<EmployeeDto>>.SuccessReturn(employees).ToActionResult();
        }
    }
}
