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

    public async Task<IEnumerable<Employee>> GetsAsync()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    public async Task<IEnumerable<Employee>> GetsByPropertyAsync(Expression<Func<Employee, bool>> predicate)
    {
        return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
    }

    public async Task UpdateAsync(string MSHT, Employee entity)
    {
        var existingEmployee = await _dbSet.FirstOrDefaultAsync(e => e.MSHT == MSHT);
        if (existingEmployee is null) return;
        _context.Entry(existingEmployee).CurrentValues.SetValues(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteByMshtAsync(string msht)
    {
        var employee = await _dbSet.FirstOrDefaultAsync(e => e.MSHT == msht);
        if (employee is null) return;

        _dbSet.Remove(employee);
        await _context.SaveChangesAsync();
    }
}
