using Application.DTO;
using Application.Interfaces.Service;
using Infrastructure.Repositories;

namespace Application.Services
{
    public class AttendanceLogService(
        IAttendanceLogRepository attendanceLogRepository,
        IEmployeeRepository employeeRepository,
        IPositionRepository positionRepository,
        IDepartmentRepository departmentRepository,
        ILocationRepository locationRepository
    ) : IAttendanceLogService
    {
        public async Task<IEnumerable<AttendanceLogDashboardDto>> GetAttendanceLogs(int month, int year)
        {
            // 1️⃣ Validate tháng hợp lệ
            if (month < 1 || month > 12)
                throw new ArgumentException("Month must be between 1 and 12");

            // 2️⃣ Xác định ngày đầu và cuối tháng
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            // 3️⃣ Lấy tất cả log trong tháng
            var logs = await attendanceLogRepository.GetByDateRangeAsync(startDate, endDate);

            if (logs == null || !logs.Any())
                return [];

            // 4️⃣ Lấy danh sách nhân viên liên quan
            var employeeIds = logs.Select(l => l.EmployeeId).Distinct().ToList();
            var employees = await employeeRepository.GetsByPropertyAsync(e => employeeIds.Contains(e.Id));

            // 5️⃣ Load toàn bộ Positions, Departments, Locations (để join trong RAM)
            var positions = await positionRepository.GetsAsync();
            var departments = await departmentRepository.GetsAsync();
            var locations = await locationRepository.GetsAsync();

            // 6️⃣ Tổng hợp dữ liệu theo nhân viên
            var results = logs
                .GroupBy(log => log.EmployeeId)
                .Select(g =>
                {
                    var emp = employees.FirstOrDefault(e => e.Id == g.Key);
                    if (emp == null)
                        return null;

                    var position = positions.FirstOrDefault(p => p.Id == emp.PositionId);
                    var department = departments.FirstOrDefault(d => d.Id == emp.DepartmentId);
                    var location = locations.FirstOrDefault(l => l.Id == emp.LocationId);

                    var totalDaysInMonth = DateTime.DaysInMonth(year, month);
                    var presentDays = g.Count(); // số ngày có chấm công
                    var fullManDays = g.Count(l => l.IsFullManDay == true);
                    var totalHours = g.Sum(l => l.WorkingHours ?? 0);

                    return new AttendanceLogDashboardDto
                    {
                        Code = emp.Code,
                        FullName = emp.Name,
                        Position = position?.Name ?? "N/A",
                        Department = department?.Name ?? "N/A",
                        Location = location?.Name ?? "N/A",
                        TotalHours = Math.Round(totalHours, 1),
                        // Có thể mở rộng thêm:
                        Workdays = fullManDays,
                        AbsentDays = totalDaysInMonth - presentDays,
                        TotalDaysInMonth = totalDaysInMonth
                    };
                })
                .Where(x => x != null)
                .OrderBy(x => x!.Code)
                .ToList()!;

            return results;
        }
    }
}
