using Infrastructure.Entities;
using Infrastructure.GenericRepository;
using Infrastructure.GenericRepository.Read;

namespace Infrastructure.Repositories;

public interface IEmployeeRepository : IGetByPropertyAsync<Employee>, ICreateRepository<Employee>, IUpdateRepository<Employee>, IDeleteRepository
{

}
