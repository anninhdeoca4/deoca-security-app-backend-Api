using Infrastructure.Entities;
using Infrastructure.Repositories;

namespace Infrastructure.Persistence;

public class PositionRepository(AppDbContext context) : IPositionRepository
{
    public async Task<Position?> GetByIdAsync(int id)
    {
        return await context.Positions.FindAsync(id);
    }
}
