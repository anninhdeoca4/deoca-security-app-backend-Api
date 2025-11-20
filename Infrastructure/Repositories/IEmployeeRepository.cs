using Infrastructure.Entities;
using Infrastructure.GenericRepository;
using Infrastructure.GenericRepository.Read;

namespace Infrastructure.Repositories;

public interface IEmployeeRepository : IReadRepository<Employee>, ICreateRepository<Employee>, IUpdateRepository<Employee>, IDeleteRepository
{
    Task<Employee?> GetLastEmployeeByCodeAsync();
}
