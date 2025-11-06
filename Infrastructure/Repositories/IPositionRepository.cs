using System;
using Infrastructure.Entities;
using Infrastructure.GenericRepository.Read;

namespace Infrastructure.Repositories;

public interface IPositionRepository : IGetByIdAsync<Position>
{

}
