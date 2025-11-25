using Infrastructure.Entities;
using Infrastructure.GenericRepository;
namespace Infrastructure.Repositories;

public interface IAttendanceLogRepository : IReadRepository<AttendanceLog>, ICreateRepository<AttendanceLog>, IUpdateRepository<AttendanceLog>, IDeleteRepository
{
    Task<AttendanceLog> GetTodayLogAsync(string MSHT, DateTime date);

    // === MỚI: DÀNH CHO BÁO CÁO THÁNG ===
    Task<IEnumerable<AttendanceLog>> GetByDateRangeAsync(DateOnly startDate, DateOnly endDate);
    Task<IEnumerable<AttendanceLog>> GetByEmployeeAndMonthAsync(string MSHT, int year, int month);
    Task<int> CountFullManDaysAsync(string MSHT, int year, int month);
    Task<double> SumWorkingHoursAsync(string MSHT, int year, int month);
    Task<AttendanceLog?> GetLatestIncompleteLogAsync(string MSHT);
}
