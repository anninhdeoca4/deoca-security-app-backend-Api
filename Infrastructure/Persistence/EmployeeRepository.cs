using System.Linq.Expressions;
using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class EmployeeRepository(AppDbContext context) : IEmployeeRepository
{
    public async Task<Employee?> GetByPropertyAsync(Expression<Func<Employee, bool>> predicate)
    {
        var employee = await context.Employees.AsNoTracking().FirstOrDefaultAsync(predicate);
        return employee;
    }
}
