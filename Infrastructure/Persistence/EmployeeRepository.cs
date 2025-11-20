using System.Linq.Expressions;
using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;
    private readonly DbSet<Employee> _dbSet;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<Employee>();
    }

    public async Task CreateAsync(Employee entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        var employee = await _dbSet.FindAsync(id);
        if (employee is null) return;

        _dbSet.Remove(employee);
        await _context.SaveChangesAsync();
    }

    public async Task<Employee?> GetByPropertyAsync(Expression<Func<Employee, bool>> predicate)
    {
        return await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);
    }

    public async Task<Employee?> GetLastEmployeeByCodeAsync()
    {
        return await _dbSet
       .AsNoTracking()
       .OrderByDescending(e => e.Code)
       .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Employee>> GetsAsync()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    public async Task<IEnumerable<Employee>> GetsByPropertyAsync(Expression<Func<Employee, bool>> predicate)
    {
        return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
    }

    public async Task UpdateAsync(int id, Employee entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var existing = await _dbSet.FirstOrDefaultAsync(e => e.Id == id) ?? throw new KeyNotFoundException($"Không tìm thấy Employee với Id = {id}");
        // Update các trường cần thiết
        existing.Name = entity.Name;
        existing.PositionId = entity.PositionId;
        existing.DepartmentId = entity.DepartmentId;
        existing.AvatarUrl = entity.AvatarUrl;
        existing.Phone = entity.Phone;
        existing.LocationId = entity.LocationId;
        existing.Email = entity.Email;
        // Add more fields if needed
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
