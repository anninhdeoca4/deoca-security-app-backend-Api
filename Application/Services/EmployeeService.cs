using Application.DTO;
using Application.Interfaces.Service;
using Infrastructure.Entities;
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

        public async Task<bool> CreateEmployeeAsync(CreateEmployeeRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            await EnsureEmployeeDoesNotExistAsync(request.MSHT, request.MSNV);
            await EnsureReferenceDataExistsAsync(request.PositionId, request.DepartmentId, request.LocationId);

            Employee employee = new()
            {
                MSHT = request.MSHT,
                MSNV = request.MSNV,
                Name = request.Name,
                StartDate = request.StartDate == default ? DateOnly.FromDateTime(DateTime.UtcNow) : request.StartDate,
                LeaveDate = request.LeaveDate,
                Phone = request.Phone,
                Email = request.Email,
                AvatarUrl = request.AvatarUrl,
                PositionId = request.PositionId,
                DepartmentId = request.DepartmentId,
                LocationId = request.LocationId,
                Status = request.Status
            };

            await employeeRepository.CreateAsync(employee);
            return true;
        }

        public async Task<bool> UpdateEmployeeAsync(UpdateEmployeeRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            var existingEmployee = await employeeRepository.GetByPropertyAsync(e => e.MSHT == request.MSHT)
                ?? throw new KeyNotFoundException($"Không tìm thấy nhân viên với mã {request.MSHT}");

            if (!string.Equals(existingEmployee.MSNV, request.MSNV, StringComparison.OrdinalIgnoreCase))
            {
                var duplicatedEmployee = await employeeRepository.GetByPropertyAsync(e => e.MSNV == request.MSNV && e.MSHT != request.MSHT);
                if (duplicatedEmployee != null)
                {
                    throw new InvalidOperationException($"Mã nhân viên {request.MSNV} đã tồn tại.");
                }
            }

            await EnsureReferenceDataExistsAsync(request.PositionId, request.DepartmentId, request.LocationId);

            Employee employee = new()
            {
                MSHT = request.MSHT,
                MSNV = request.MSNV,
                Name = request.Name,
                StartDate = request.StartDate == default ? existingEmployee.StartDate : request.StartDate,
                LeaveDate = request.LeaveDate,
                Phone = request.Phone,
                Email = request.Email,
                AvatarUrl = request.AvatarUrl,
                PositionId = request.PositionId,
                DepartmentId = request.DepartmentId,
                LocationId = request.LocationId,
                Status = request.Status
            };

            await employeeRepository.UpdateAsync(request.MSHT, employee);
            return true;
        }

        public async Task<bool> DeleteEmployeeAsync(string msht)
        {
            if (string.IsNullOrWhiteSpace(msht))
            {
                throw new ArgumentException("MSHT không được để trống.", nameof(msht));
            }

            var existingEmployee = await employeeRepository.GetByPropertyAsync(e => e.MSHT == msht)
                ?? throw new KeyNotFoundException($"Không tìm thấy nhân viên với mã {msht}");

            await employeeRepository.DeleteByMshtAsync(msht);
            return true;
        }

        private async Task EnsureEmployeeDoesNotExistAsync(string msht, string msnv)
        {
            var duplicated = await employeeRepository.GetByPropertyAsync(e => e.MSHT == msht || e.MSNV == msnv);
            if (duplicated != null)
            {
                throw new InvalidOperationException("MSHT hoặc MSNV đã tồn tại.");
            }
        }

        private async Task EnsureReferenceDataExistsAsync(int positionId, int departmentId, int locationId)
        {
            var position = await positionRepository.GetByPropertyAsync(p => p.Id == positionId);
            if (position == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy chức danh với Id = {positionId}");
            }

            var department = await departmentRepository.GetByPropertyAsync(d => d.Id == departmentId);
            if (department == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy phòng ban với Id = {departmentId}");
            }

            var location = await locationRepository.GetByPropertyAsync(l => l.Id == locationId);
            if (location == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy địa điểm với Id = {locationId}");
            }
        }
    }
}
