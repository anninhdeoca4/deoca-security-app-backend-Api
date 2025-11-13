using Application.DTO;

namespace Application.Interfaces.Service
{
    public interface IAttendanceLogService
    {
        Task<IEnumerable<AttendanceLogDashboardDto>> GetAttendanceLogs(int month,int year);
    }
}
