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
        // =====================================================
        // 1. TỔNG QUAN THÁNG (1 dòng / nhân viên)
        // =====================================================
        public async Task<IEnumerable<AttendanceLogDashboardDto>> GetAttendanceLogs(int month, int year)
        {
            // 1. Validate tháng
            if (month < 1 || month > 12)
                throw new ArgumentException("Month must be between 1 and 12", nameof(month));

            // 2. Xác định ngày đầu và cuối tháng
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            // 3. Lấy tất cả log trong tháng
            var logs = await attendanceLogRepository.GetByDateRangeAsync(startDate, endDate);
            if (logs == null || !logs.Any())
                return Enumerable.Empty<AttendanceLogDashboardDto>();

            // 4. Lấy danh sách nhân viên liên quan
            var employeeIds = logs.Select(l => l.EmployeeId).Distinct().ToList();
            var employees = await employeeRepository.GetsByPropertyAsync(e => employeeIds.Contains(e.Id));
            if (!employees.Any())
                return Enumerable.Empty<AttendanceLogDashboardDto>();

            // 5. Load toàn bộ dữ liệu tham chiếu (Position, Department, Location)
            var positions = (await positionRepository.GetsAsync()).ToDictionary(p => p.Id, p => p.Name);
            var departments = (await departmentRepository.GetsAsync()).ToDictionary(d => d.Id, d => d.Name);
            var locations = (await locationRepository.GetsAsync()).ToDictionary(l => l.Id, l => l.Name);

            // 6. Tổng hợp theo nhân viên
            var totalDaysInMonth = DateTime.DaysInMonth(year, month);

            var results = logs
                .GroupBy(log => log.EmployeeId)
                .Select(g =>
                {
                    var emp = employees.FirstOrDefault(e => e.Id == g.Key);
                    if (emp == null) return null;

                    var fullManDays = g.Count(l => l.IsFullManDay == true);
                    var presentDays = g.Count();
                    var totalHours = g.Sum(l => l.WorkingHours ?? 0);

                    return new AttendanceLogDashboardDto
                    {
                        Code = emp.Code,
                        FullName = emp.Name,
                        Position = positions.GetValueOrDefault(emp.PositionId, "N/A"),
                        Department = departments.GetValueOrDefault(emp.DepartmentId, "N/A"),
                        Location = locations.GetValueOrDefault(emp.LocationId, "N/A"),
                        Year = year,
                        Month = month,
                        TotalHours = Math.Round(totalHours, 1),
                        Workdays = fullManDays,
                        AbsentDays = totalDaysInMonth - presentDays,
                        TotalDaysInMonth = totalDaysInMonth
                    };
                })
                .Where(x => x != null)!
                .OrderBy(x => x.Code)
                .ToList();

            return results;
        }

        // =====================================================
        // 2. CHI TIẾT 1 NHÂN VIÊN TRONG THÁNG
        // =====================================================
        public async Task<AttendanceLogDetailDto?> GetEmployeeMonthlyDetailAsync(string msnv, int year, int month)
        {
            // 1. Validate
            if (month < 1 || month > 12)
                throw new ArgumentException("Month must be between 1 and 12", nameof(month));

            // 2. Tìm nhân viên theo mã
            var employee = await employeeRepository.GetsByPropertyAsync(e => e.Code == msnv);
            var emp = employee.FirstOrDefault();
            if (emp == null)
                return null;

            // 3. Xác định khoảng ngày
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            var totalDaysInMonth = DateTime.DaysInMonth(year, month);

            // 4. Lấy log của nhân viên trong tháng
            var logs = await attendanceLogRepository.GetByEmployeeAndMonthAsync(emp.Id, year, month);

            // 5. Load tham chiếu
            var position = await positionRepository.GetByPropertyAsync(p => p.Id == emp.PositionId);
            var department = await departmentRepository.GetByPropertyAsync(d => d.Id == emp.DepartmentId);
            var location = await locationRepository.GetByPropertyAsync(l => l.Id == emp.LocationId);

            // 6. Tạo danh sách 31 ngày
            var days = new List<DailyAttendanceDto>();
            for (int day = 1; day <= totalDaysInMonth; day++)
            {
                var log = logs.FirstOrDefault(l => l.CheckInTime.Day == day);
                days.Add(new DailyAttendanceDto
                {
                    Day = day,
                    Status = log == null ? "" :
                             log.IsFullManDay == true ? "1" : "-",
                    Hours = log?.WorkingHours,
                    CheckIn = log?.CheckInTime.ToString("HH:mm"),
                    CheckOut = log?.CheckOutTime?.ToString("HH:mm"),
                    Note = log?.Note
                });
            }

            // 7. Tính tổng hợp
            var workdays = logs.Count(l => l.IsFullManDay == true);
            var absentDays = totalDaysInMonth - logs.Count();
            var totalHours = Math.Round(logs.Sum(l => l.WorkingHours ?? 0), 1);

            // 8. Trả về DTO
            return new AttendanceLogDetailDto
            {
                EmpId = emp.Code,
                FullName = emp.Name,
                Position = position?.Name ?? "Nhân viên",
                Department = department?.Name ?? "N/A",
                Location = location?.Name ?? "N/A",
                
                Month = $"{month:00}/{year}",
                TotalDaysInMonth = totalDaysInMonth,
                Workdays = workdays,
                AbsentDays = absentDays,
                TotalHours = totalHours,
                Days = days
            };
        }
    }
}