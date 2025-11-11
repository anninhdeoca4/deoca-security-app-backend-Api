using Infrastructure.Entities;
using Infrastructure.GenericRepository;

namespace Infrastructure.Repositories;

public interface IReportRepository : ICreateRepository<Report>, IReadRepository<Report>, IUpdateRepository<Report>, IDeleteRepository
{

}
