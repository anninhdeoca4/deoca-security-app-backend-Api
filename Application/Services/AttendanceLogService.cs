using Application.DTO;
using Application.Interfaces.Service;
using Infrastructure.Entities;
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
        public async Task<IEnumerable<AttendanceLogFullExcelDto>> GetAllEmployeeMonthlyDetailForExcelAsync(int month, int year, bool isSimplify)
        {
            // Validate
            if (month < 1 || month > 12) throw new ArgumentException("Tháng không hợp lệ");

            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            var totalDays = endDate.Day;

            // 1. Lấy toàn bộ log trong tháng
            var logs = await attendanceLogRepository.GetByDateRangeAsync(startDate, endDate);
            var logsByEmp = logs.GroupBy(x => x.MSHT)
                                .ToDictionary(g => g.Key, g => g.ToList());

            // 2. Lấy tất cả nhân viên (có log hoặc không cũng được, tùy yêu cầu)
            var allEmployees = await employeeRepository.GetsAsync(); // hoặc chỉ lấy có log

            // 3. Dữ liệu tham chiếu
            var posDict = (await positionRepository.GetsAsync()).ToDictionary(x => x.Id, x => x.Name ?? "N/A");
            var deptDict = (await departmentRepository.GetsAsync()).ToDictionary(x => x.Id, x => x.Name ?? "N/A");
            var locDict = (await locationRepository.GetsAsync()).ToDictionary(x => x.Id, x => x.Name ?? "N/A");

            var result = new List<AttendanceLogFullExcelDto>();

            int globalStt = 1;
            foreach (var emp in allEmployees.OrderBy(e => e.LocationId).ThenBy(e => e.MSHT))
            {
                var empLogs = logsByEmp.GetValueOrDefault(emp.MSHT) ?? [];

                var row = new AttendanceLogFullExcelDto
                {
                    STT = globalStt++,
                    MSNV = emp.MSNV,
                    MSHT = emp.MSHT,
                    HoTen = emp.Name,
                    NgayVaoCongTy = emp.StartDate.ToString("dd/MM/yyyy") ?? "N/A",
                    ChucVu = posDict.GetValueOrDefault(emp.PositionId, "N/A"),
                    PhongBan = deptDict.GetValueOrDefault(emp.DepartmentId, "N/A"),
                    KhuVuc = locDict.GetValueOrDefault(emp.LocationId, "N/A"),
                    
                };

                // Điền 31 ngày
                for (int day = 1; day <= 31; day++)
                {
                    if (day > totalDays)
                    {
                        row.DailyStatus[day - 1] = "";
                        continue;
                    }

                    var log = empLogs.FirstOrDefault(l => l.CheckInTime.Day == day);

                    if (log == null)
                    {
                        row.DailyStatus[day - 1] = "-"; // hoặc để trống tùy yêu cầu
                    }
                    else
                    {
                        if (isSimplify)
                        {
                            if (log.IsFullManDay == true)
                                row.DailyStatus[day - 1] = "1";
                            else if (log.IsFullManDay == false && log.WorkingHours >= 4 || log.IsFullManDay == false && log.WorkingHours > 6) // tùy quy định nửa công
                                row.DailyStatus[day - 1] = "0.5";
                            else if (log.Note?.Contains("phép", StringComparison.OrdinalIgnoreCase) == true)
                                row.DailyStatus[day - 1] = "F";
                            else
                                row.DailyStatus[day - 1] = "0.5";
                        }
                        else
                        {
                            row.DailyStatus[day - 1] = log.WorkingHours.ToString() ?? "0";
                        }
                    }
                }

                result.Add(row);
            }

            return result;
        }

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
            var employeeIds = logs.Select(l => l.MSHT).Distinct().ToList();
            var employees = await employeeRepository.GetsByPropertyAsync(e => employeeIds.Contains(e.MSHT));
            if (!employees.Any())
                return Enumerable.Empty<AttendanceLogDashboardDto>();

            // 5. Load toàn bộ dữ liệu tham chiếu (Position, Department, Location)
            var positions = (await positionRepository.GetsAsync()).ToDictionary(p => p.Id, p => p.Name);
            var departments = (await departmentRepository.GetsAsync()).ToDictionary(d => d.Id, d => d.Name);
            var locations = (await locationRepository.GetsAsync()).ToDictionary(l => l.Id, l => l.Name);

            // 6. Tổng hợp theo nhân viên
            var totalDaysInMonth = DateTime.DaysInMonth(year, month);

            var results = logs
                .GroupBy(log => log.MSHT)
                .Select(g =>
                {
                    var emp = employees.FirstOrDefault(e => e.MSHT == g.Key);
                    if (emp == null) return null;

                    var fullManDays = g.Count(l => l.IsFullManDay == true);
                    var presentDays = g.Count();
                    var totalHours = g.Sum(l => l.WorkingHours ?? 0);

                    return new AttendanceLogDashboardDto
                    {
                        MSHT = emp.MSHT,
                        MSNV = emp.MSNV,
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
                .OrderBy(x => x.MSHT)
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
            var employee = await employeeRepository.GetsByPropertyAsync(e => e.MSHT == msnv);
            var emp = employee.FirstOrDefault();
            if (emp == null)
                return null;

            // 3. Xác định khoảng ngày
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            var totalDaysInMonth = DateTime.DaysInMonth(year, month);

            // 4. Lấy log của nhân viên trong tháng
            var logs = await attendanceLogRepository.GetByEmployeeAndMonthAsync(emp.MSHT, year, month);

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
                    Hours = log?.WorkingHours ?? 0,
                    CheckIn = log?.CheckInTime.ToString("HH:mm") ?? "-",
                    CheckOut = log?.CheckOutTime?.ToString("HH:mm") ?? "-",
                    Note = log?.Note ?? "-",
                    CheckInLatitude = log?.CheckInLatitude,
                    CheckInLongtitude = log?.CheckInLongitude,
                    CheckOutLatitude = log?.CheckOutLatitude,
                    CheckOutLongtitude = log?.CheckOutLongitude
                });
            }

            // 7. Tính tổng hợp
            var workdays = logs.Count(l => l.IsFullManDay == true);
            var absentDays = totalDaysInMonth - logs.Count();
            var totalHours = Math.Round(logs.Sum(l => l.WorkingHours ?? 0), 1);

            // 8. Trả về DTO
            return new AttendanceLogDetailDto
            {
                MSHT = emp.MSHT,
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