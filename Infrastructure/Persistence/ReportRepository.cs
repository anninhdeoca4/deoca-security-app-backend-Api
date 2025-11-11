using System.Linq.Expressions;
using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class ReportRepository : IReportRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Report> _dbSet;

        public ReportRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<Report>();
        }

        public async Task CreateAsync(Report entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteByIdAsync(int id)
        {
            var report = await _dbSet.FindAsync(id);
            if (report is null) return;

            _dbSet.Remove(report);
            await _context.SaveChangesAsync();
        }

        public async Task<Report?> GetByPropertyAsync(Expression<Func<Report, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<Report>> GetsAsync()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<Report>> GetsByPropertyAsync(Expression<Func<Report, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
        }

        public async Task UpdateAsync(int id, Report entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var existing = await _dbSet.FirstOrDefaultAsync(r => r.Id == id) ?? throw new KeyNotFoundException($"Không tìm thấy Report với Id = {id}");

            // Cập nhật các trường cần thiết
            existing.Title = entity.Title;
            existing.Content = entity.Content;
            existing.CreatedAt = entity.CreatedAt;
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
