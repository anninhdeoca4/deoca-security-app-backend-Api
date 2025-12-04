using Application.DTO;

namespace Application.Interfaces.Service
{
    public interface IEmployeeService
    {
        public Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync();
    }
}
