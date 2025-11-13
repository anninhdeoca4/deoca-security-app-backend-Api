using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Persistence;

public class PositionRepository : IPositionRepository
{
    private readonly AppDbContext _context;
    private readonly DbSet<Position> _dbSet;

    public PositionRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<Position>();
    }

    public async Task CreateAsync(Position entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }


    public async Task DeleteByIdAsync(int id)
    {
        var position = await _dbSet.FindAsync(id);
        if (position is null) return;

        _dbSet.Remove(position);
        await _context.SaveChangesAsync();
    }

    public async Task<Position?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<Position?> GetByPropertyAsync(Expression<Func<Position, bool>> predicate)
    {
        return await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);

    }

    public async Task<IEnumerable<Position>> GetsAsync()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    public Task<IEnumerable<Position>> GetsByPropertyAsync(Expression<Func<Position, bool>> predicate)
    {
        throw new NotImplementedException();
    }

    public async Task UpdateAsync(int id, Position entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var existing = await _dbSet.FirstOrDefaultAsync(x => x.Id == id) ?? throw new KeyNotFoundException($"Không tìm thấy Position với Id = {id}");
        existing.Name = entity.Name;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new InvalidOperationException("Dữ liệu đã bị thay đổi trước khi lưu.", ex);
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Lỗi khi cập nhật dữ liệu trong CSDL.", ex);
        }
    }
}
