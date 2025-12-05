using API.Extentions;
using Application;
using Application.DTO;
using Application.Interfaces.Service;
using System.Collections.Generic;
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

        [HttpPut("update")]
        public async Task<IActionResult> UpdateEmployeeAsync([FromBody] UpdateEmployeeRequest request)
        {
            if (request == null)
            {
                return BaseResponse<string>.BadRequest("Thiếu dữ liệu nhân viên").ToActionResult();
            }

            try
            {
                await employeeService.UpdateEmployeeAsync(request);
                return BaseResponse<string>.SuccessReturn("Cập nhật nhân viên thành công").ToActionResult();
            }
            catch (KeyNotFoundException ex)
            {
                return BaseResponse<string>.NotFound(ex.Message).ToActionResult();
            }
            catch (InvalidOperationException ex)
            {
                return BaseResponse<string>.BadRequest(ex.Message).ToActionResult();
            }
            catch (Exception)
            {
                return BaseResponse<string>.InternalServerError("Không thể cập nhật nhân viên").ToActionResult();
            }
        }

        [HttpDelete("delete/{msht}")]
        public async Task<IActionResult> DeleteEmployeeAsync(string msht)
        {
            if (string.IsNullOrWhiteSpace(msht))
            {
                return BaseResponse<string>.BadRequest("MSHT không hợp lệ").ToActionResult();
            }

            try
            {
                await employeeService.DeleteEmployeeAsync(msht);
                return BaseResponse<string>.SuccessReturn("Xóa nhân viên thành công").ToActionResult();
            }
            catch (KeyNotFoundException ex)
            {
                return BaseResponse<string>.NotFound(ex.Message).ToActionResult();
            }
            catch (Exception)
            {
                return BaseResponse<string>.InternalServerError("Không thể xóa nhân viên").ToActionResult();
            }
        }
    }
}
