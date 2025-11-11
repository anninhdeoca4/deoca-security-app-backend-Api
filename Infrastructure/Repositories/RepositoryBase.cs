using System.Linq.Expressions;
using Infrastructure.GenericRepository;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public abstract class RepositoryBase<T> : IReadRepository<T>, ICreateRepository<T> where T : class
{
    protected readonly AppDbContext? context;
    protected readonly DbSet<T>? dbSet;
    public RepositoryBase(AppDbContext context)
    {
        this.context = context;
        dbSet = this.context.Set<T>();
    }
    public async Task CreateAsync(T entity)
    {
        if (dbSet == null || context == null) throw new NullReferenceException();
        await dbSet.AddAsync(entity);
        await context.SaveChangesAsync();
    }
    public async Task<T?> GetByPropertyAsync(Expression<Func<T, bool>> predicate)
    {
        if (dbSet == null) throw new NullReferenceException();
        return await dbSet
       .AsNoTracking()
       .FirstOrDefaultAsync(predicate);
    }
    public async Task<IEnumerable<T>> GetsAsync()
    {
        if (dbSet == null) throw new NullReferenceException();
        return await dbSet.ToListAsync();
    }
    public async Task<IEnumerable<T>> GetsByPropertyAsync(Expression<Func<T, bool>> predicate)
    {
        if (dbSet == null) throw new NullReferenceException();
        var entities = await dbSet
            .AsNoTracking()
            .Where(predicate)
            .ToListAsync();
        return entities;
    }
}
