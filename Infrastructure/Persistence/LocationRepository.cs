using System.Linq.Expressions;
using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class LocationRepository : ILocationRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Location> _dbSet;

        public LocationRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<Location>();
        }

        public async Task CreateAsync(Location entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteByIdAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Location?> GetByPropertyAsync(Expression<Func<Location, bool>> predicate)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<Location>> GetsAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<IEnumerable<Location>> GetsByPropertyAsync(Expression<Func<Location, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }
    }
}
