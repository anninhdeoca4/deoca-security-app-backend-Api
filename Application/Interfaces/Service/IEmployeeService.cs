using Application.DTO;

namespace Application.Interfaces.Service
{
    public interface IEmployeeService
    {
        public Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync();
        public Task<bool> CreateEmployeeAsync(CreateEmployeeRequest request);
        public Task<bool> UpdateEmployeeAsync(UpdateEmployeeRequest request);
        public Task<bool> DeleteEmployeeAsync(string msht);
    }
}
