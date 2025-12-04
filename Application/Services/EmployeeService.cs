using Application.DTO;
using Application.Interfaces.Service;
using Infrastructure.Persistence;
using Infrastructure.Repositories;

namespace Application.Services
{
    public class EmployeeService(IEmployeeRepository employeeRepository,IPositionRepository positionRepository, IDepartmentRepository departmentRepository, ILocationRepository locationRepository) : IEmployeeService
    {
        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
        {
            // 2. Lấy tất cả nhân viên
            var allEmployees = await employeeRepository.GetsAsync();

            // 3. Dữ liệu tham chiếu
            var posDict = (await positionRepository.GetsAsync()).ToDictionary(x => x.Id, x => x.Name ?? "N/A");
            var deptDict = (await departmentRepository.GetsAsync()).ToDictionary(x => x.Id, x => x.Name ?? "N/A");
            var locDict = (await locationRepository.GetsAsync()).ToDictionary(x => x.Id, x => x.Name ?? "N/A");

            var result = new List<EmployeeDto>();
            foreach (var emp in allEmployees)
            {
                var empDto = new EmployeeDto
                {
                    MSHT = emp.MSHT,
                    MSNV = emp.MSNV,
                    StartDate = emp.StartDate,
                    LeaveDate = emp.LeaveDate,
                    Name = emp.Name,
                    Phone = emp.Phone,
                    Email = emp.Email,
                    Position = posDict.ContainsKey(emp.PositionId) ? posDict[emp.PositionId] : "N/A",
                    Department = deptDict.ContainsKey(emp.DepartmentId) ? deptDict[emp.DepartmentId] : "N/A",
                    Location = locDict.ContainsKey(emp.LocationId) ? locDict[emp.LocationId] : "N/A",
                    Status = emp.Status
                };
                result.Add(empDto);
            }
            return result;
        }
    }
}
