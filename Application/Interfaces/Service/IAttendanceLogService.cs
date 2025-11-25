using Application.DTO;

namespace Application.Interfaces.Service
{
    public interface IAttendanceLogService
    {
        Task<IEnumerable<AttendanceLogDashboardDto>> GetAttendanceLogs(int month,int year);
        Task<IEnumerable<AttendanceLogFullExcelDto>> GetAllEmployeeMonthlyDetailForExcelAsync(int month, int year, bool isSimplify);

        Task<AttendanceLogDetailDto?> GetEmployeeMonthlyDetailAsync(string msnv, int year, int month);
    }
}
