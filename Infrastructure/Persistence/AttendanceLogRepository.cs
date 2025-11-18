using Infrastructure.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Repositories
{
    public class AttendanceLogRepository : IAttendanceLogRepository
    {
        private readonly AppDbContext _context;

        public AttendanceLogRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<AttendanceLog?> GetLatestIncompleteLogAsync(int employeeId)
        {
            return await _context.AttendanceLogs
                .Where(x => x.EmployeeId == employeeId && x.CheckOutTime == null)
                .OrderByDescending(x => x.CheckInTime)
                .FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<AttendanceLog>> GetsAsync()
        {
            return await _context.AttendanceLogs
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<AttendanceLog?> GetByPropertyAsync(Expression<Func<AttendanceLog, bool>> predicate)
        {
            return await _context.AttendanceLogs
                .AsNoTracking()
                .FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<AttendanceLog>> GetsByPropertyAsync(Expression<Func<AttendanceLog, bool>> predicate)
        {
            return await _context.AttendanceLogs
                .AsNoTracking()
                .Where(predicate)
                .ToListAsync();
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

        public async Task<AttendanceLog?> GetTodayLogAsync(int employeeId, DateTime date)
        {
            return await _context.AttendanceLogs
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.EmployeeId == employeeId &&
                    x.CheckInTime.Date == date.Date);
        }

        // ========================================
        // === CÁC METHOD MỚI CHO BÁO CÁO THÁNG ===
        // ========================================

        /// <summary>
        /// Lấy tất cả log trong khoảng ngày (bao gồm cả check-in/check-out)
        /// </summary>
        public async Task<IEnumerable<AttendanceLog>> GetByDateRangeAsync(DateOnly startDate, DateOnly endDate)
        {
            var start = startDate.ToDateTime(TimeOnly.MinValue);
            var end = endDate.ToDateTime(TimeOnly.MaxValue);

            return await _context.AttendanceLogs
                .AsNoTracking()
                .Include(x => x.Employee)
                .Where(x => x.CheckInTime >= start && x.CheckInTime <= end)
                .ToListAsync();
        }

        /// <summary>
        /// Lấy log của 1 nhân viên trong 1 tháng
        /// </summary>
        public async Task<IEnumerable<AttendanceLog>> GetByEmployeeAndMonthAsync(int employeeId, int year, int month)
        {
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var start = startDate.ToDateTime(TimeOnly.MinValue);
            var end = endDate.ToDateTime(TimeOnly.MaxValue);

            return await _context.AttendanceLogs
                .AsNoTracking()
                .Where(x =>
                    x.EmployeeId == employeeId &&
                    x.CheckInTime >= start &&
                    x.CheckInTime <= end)
                .ToListAsync();
        }

        /// <summary>
        /// Đếm số ngày công đầy đủ (IsFullManDay = true)
        /// </summary>
        public async Task<int> CountFullManDaysAsync(int employeeId, int year, int month)
        {
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var start = startDate.ToDateTime(TimeOnly.MinValue);
            var end = endDate.ToDateTime(TimeOnly.MaxValue);

            return await _context.AttendanceLogs
                .Where(x =>
                    x.EmployeeId == employeeId &&
                    x.CheckInTime >= start &&
                    x.CheckInTime <= end &&
                    x.IsFullManDay == true)
                .CountAsync();
        }

        /// <summary>
        /// Tính tổng giờ làm trong tháng
        /// </summary>
        public async Task<double> SumWorkingHoursAsync(int employeeId, int year, int month)
        {
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var start = startDate.ToDateTime(TimeOnly.MinValue);
            var end = endDate.ToDateTime(TimeOnly.MaxValue);

            var totalMinutes = await _context.AttendanceLogs
                .Where(x =>
                    x.EmployeeId == employeeId &&
                    x.CheckInTime >= start &&
                    x.CheckInTime <= end &&
                    x.WorkingHours != null)
                .SumAsync(x => (double?)x.WorkingHours * 60) ?? 0;

            return Math.Round(totalMinutes / 60, 1);
        }
    }
}