using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Persistence
{
    public class AttendanceLogRepository : IAttendanceLogRepository
    {
        private readonly AppDbContext _context;

        public AttendanceLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AttendanceLog>> GetsAsync()
        {
            return await _context.AttendanceLogs.ToListAsync();
        }

        public async Task<AttendanceLog?> GetByPropertyAsync(Expression<Func<AttendanceLog, bool>> predicate)
        {
            return await _context.AttendanceLogs.FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<AttendanceLog>> GetsByPropertyAsync(Expression<Func<AttendanceLog, bool>> predicate)
        {
            return await _context.AttendanceLogs.Where(predicate).ToListAsync();
        }

        public async Task CreateAsync(AttendanceLog entity)
        {
            _context.AttendanceLogs.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, AttendanceLog entity)
        {
            var existing = await _context.AttendanceLogs.FindAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"AttendanceLog with Id {id} not found");

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteByIdAsync(int id)
        {
            var existing = await _context.AttendanceLogs.FindAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"AttendanceLog with Id {id} not found");

            _context.AttendanceLogs.Remove(existing);
            await _context.SaveChangesAsync();
        }

        public async Task<AttendanceLog> GetTodayLogAsync(int employeeId, DateTime date)
        {
            return await _context.AttendanceLogs
                .FirstOrDefaultAsync(x =>
                    x.EmployeeId == employeeId &&
                    x.CheckInTime.Date == date);
        }
    }
}
