using System.Linq.Expressions;
using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Department> _dbSet;

        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<Department>();
        }

        public async Task CreateAsync(Department entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteByIdAsync(int id)
        {
            var department = await _dbSet.FindAsync(id);
            if (department is null) return;

            _dbSet.Remove(department);
            await _context.SaveChangesAsync();
        }

        public async Task<Department?> GetByPropertyAsync(Expression<Func<Department, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<Department>> GetsAsync()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<Department>> GetsByPropertyAsync(Expression<Func<Department, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
        }

        public async Task UpdateAsync(int id, Department entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var existing = await _dbSet.FirstOrDefaultAsync(d => d.Id == id) ?? throw new KeyNotFoundException($"Không tìm thấy Department với Id = {id}");
            // Cập nhật các trường cần thiết
            existing.Name = entity.Name;
            existing.Description = entity.Description;
            existing.Latitude = entity.Latitude;
            existing.Longitude = entity.Longitude;
            // Thêm các trường khác nếu cần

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
}
