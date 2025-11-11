using System;
using Infrastructure.Entities;
using Infrastructure.GenericRepository;

namespace Infrastructure.Repositories;

public interface IDepartmentRepository : ICreateRepository<Department>, IUpdateRepository<Department>, IReadRepository<Department>, IDeleteRepository
{

}
