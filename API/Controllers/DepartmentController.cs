using API.Extentions;
using Application;
using Application.DTO;
using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        // GET: api/department
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllDepartments()
        {
            IEnumerable<Department> departments = await _departmentRepository.GetsAsync();
            return BaseResponse<IEnumerable<Department>>.SuccessReturn(departments.OrderBy(d=>d.Id)).ToActionResult();
        }

        // GET: api/department/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            if (id <= 0)
                return BaseResponse<string>.BadRequest("Id không hợp lệ").ToActionResult();

            Department? department = await _departmentRepository.GetByPropertyAsync(d => d.Id == id);
            if (department == null)
                return BaseResponse<string>.NotFound("Không tìm thấy Department").ToActionResult();

            return BaseResponse<Department>.SuccessReturn(department).ToActionResult();
        }

        // POST: api/department/create
        [HttpPost("create")]
        public async Task<IActionResult> CreateDepartment(CreateDepartmentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return BaseResponse<string>.BadRequest("Tên phòng ban không được để trống").ToActionResult();

            var newDepartment = new Department
            {
                Name = request.Name,
                Description = request.Description,
                Longitude = request.Longitude,
                Latitude = request.Latitude
            };

            await _departmentRepository.CreateAsync(newDepartment);

            return BaseResponse<string>.SuccessReturn("Tạo phòng ban thành công").ToActionResult();
        }

        // PUT: api/department/update
        [HttpPut("update")]
        public async Task<IActionResult> UpdateDepartment(UpdateDepartmentRequest request)
        {
            if (request.Id <= 0 || string.IsNullOrWhiteSpace(request.Name))
                return BaseResponse<string>.BadRequest("Id và tên phòng ban không được để trống").ToActionResult();

            var updatedDepartment = new Department
            {
                Name = request.Name,
                Description = request.Description,
                Longitude = request.Longitude,
                Latitude = request.Latitude
            };

            try
            {
                await _departmentRepository.UpdateAsync(request.Id, updatedDepartment);
                return BaseResponse<string>.SuccessReturn("Cập nhật phòng ban thành công").ToActionResult();
            }
            catch (KeyNotFoundException ex)
            {
                return BaseResponse<string>.NotFound(ex.Message).ToActionResult();
            }
            catch (Exception ex)
            {
                return BaseResponse<string>.InternalServerError(ex.Message).ToActionResult();
            }
        }

        // DELETE: api/department/delete/{id}
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            if (id <= 0)
                return BaseResponse<string>.BadRequest("Id không hợp lệ").ToActionResult();

            try
            {
                await _departmentRepository.DeleteByIdAsync(id);
                return BaseResponse<string>.SuccessReturn("Xóa phòng ban thành công").ToActionResult();
            }
            catch (Exception ex)
            {
                return BaseResponse<string>.InternalServerError(ex.Message).ToActionResult();
            }
        }
    }
}
