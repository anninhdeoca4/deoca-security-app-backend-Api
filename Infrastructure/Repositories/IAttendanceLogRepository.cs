using Infrastructure.Entities;
using Infrastructure.GenericRepository;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;

namespace Infrastructure.Repositories;

public interface IAttendanceLogRepository : IReadRepository<AttendanceLog>, ICreateRepository<AttendanceLog>, IUpdateRepository<AttendanceLog>, IDeleteRepository
{
    Task<AttendanceLog> GetTodayLogAsync(int employeeId, DateTime date);

    // === MỚI: DÀNH CHO BÁO CÁO THÁNG ===
    Task<IEnumerable<AttendanceLog>> GetByDateRangeAsync(DateOnly startDate, DateOnly endDate);
    Task<IEnumerable<AttendanceLog>> GetByEmployeeAndMonthAsync(int employeeId, int year, int month);
    Task<int> CountFullManDaysAsync(int employeeId, int year, int month);
    Task<double> SumWorkingHoursAsync(int employeeId, int year, int month);
}
