using Infrastructure.Entities;
using Infrastructure.GenericRepository;

namespace Infrastructure.Repositories;

public interface ILocationRepository : IReadRepository<Location>, ICreateRepository<Location>, IDeleteRepository
{
    
}