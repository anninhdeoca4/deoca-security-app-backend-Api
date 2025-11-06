using Infrastructure.GenericRepository.Read;

namespace Infrastructure.GenericRepository;

public interface IReadRepository<T> : IGetsAsync<T>, IGetByPropertyAsync<T>, IGetsByPropertyAsync<T> where T : class
{
   
}