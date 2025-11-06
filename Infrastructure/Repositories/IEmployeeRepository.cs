using Infrastructure.Entities;
using Infrastructure.GenericRepository.Read;

namespace Infrastructure.Repositories;

public interface IEmployeeRepository : IGetByPropertyAsync<Employee>
{

}
