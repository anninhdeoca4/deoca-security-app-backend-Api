using Infrastructure.Entities;
using Infrastructure.GenericRepository;
using Infrastructure.GenericRepository.Read;

namespace Infrastructure.Repositories;

public interface IEmployeeRepository : IReadRepository<Employee>, ICreateRepository<Employee>, IDeleteRepository
{
    Task UpdateAsync(string MSHT, Employee entity);
    Task DeleteByMshtAsync(string msht);
}
