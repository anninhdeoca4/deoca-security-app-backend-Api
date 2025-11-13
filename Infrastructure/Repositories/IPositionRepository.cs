using System;
using Infrastructure.Entities;
using Infrastructure.GenericRepository;
using Infrastructure.GenericRepository.Read;

namespace Infrastructure.Repositories;

public interface IPositionRepository : IReadRepository<Position>,IGetsAsync<Position>, ICreateRepository<Position>, IUpdateRepository<Position>, IDeleteRepository
{

}