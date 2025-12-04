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
        // =====================================================
        // 1️⃣ GetAllEmployeeMonthlyDetailForExcelAsync - HỖ TRỢ CA ĐÊM
        // =====================================================
        public async Task<IEnumerable<AttendanceLogFullExcelDto>> GetAllEmployeeMonthlyDetailForExcelAsync(int month, int year, bool isSimplify)
        {
            if (month < 1 || month > 12) throw new ArgumentException("Tháng không hợp lệ");

            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            var totalDays = endDate.Day;

            // 1. Lấy toàn bộ log trong tháng (bao gồm cả log từ tháng trước kéo sang)
            var logs = await attendanceLogRepository.GetByDateRangeAsync(startDate.AddDays(-1), endDate.AddDays(1));
            var logsByEmp = logs.GroupBy(x => x.MSHT)
                                .ToDictionary(g => g.Key ?? string.Empty, g => g.ToList());

            // 2. Lấy tất cả nhân viên
            var allEmployees = await employeeRepository.GetsAsync();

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

                for (int day = 1; day <= 31; day++)
                {
                    if (day > totalDays)
                    {
                        row.DailyStatus[day - 1] = "";
                        continue;
                    }

                    var currentDate = new DateTime(year, month, day);

                    // GHI CA LÀM VIỆC VÀO NGÀY CHECKOUT (ngày kết thúc ca)
                    var logsForDay = empLogs.Where(log =>
                    {
                        var checkOutDate = log.CheckOutTime?.Date ?? log.CheckInTime.Date;

                        // Chỉ tính log vào ngày này nếu CheckOut rơi vào ngày này
                        return checkOutDate == currentDate;
                    }).ToList();

                    if (!logsForDay.Any())
                    {
                        row.DailyStatus[day - 1] = "-";
                        continue;
                    }

                    // Tổng số giờ làm việc của tất cả các ca kết thúc trong ngày này
                    double dailyHours = logsForDay.Sum(log => log.WorkingHours ?? 0);

                    if (isSimplify)
                    {
                        if (dailyHours >= 8) row.DailyStatus[day - 1] = "1";
                        else if (dailyHours >= 4) row.DailyStatus[day - 1] = "0.5";
                        else row.DailyStatus[day - 1] = "-";
                    }
                    else
                    {
                        row.DailyStatus[day - 1] = Math.Round(dailyHours, 2).ToString();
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
            if (month < 1 || month > 12)
                throw new ArgumentException("Month must be between 1 and 12", nameof(month));

            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var logs = await attendanceLogRepository.GetByDateRangeAsync(startDate, endDate);
            if (logs == null || !logs.Any())
                return [];

            var employeeIds = logs.Select(l => l.MSHT).Distinct().ToList();
            var employees = await employeeRepository.GetsByPropertyAsync(e => employeeIds.Contains(e.MSHT));
            if (!employees.Any())
                return [];

            var positions = (await positionRepository.GetsAsync()).ToDictionary(p => p.Id, p => p.Name);
            var departments = (await departmentRepository.GetsAsync()).ToDictionary(d => d.Id, d => d.Name);
            var locations = (await locationRepository.GetsAsync()).ToDictionary(l => l.Id, l => l.Name);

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
                .Where(x => x != null)
                .OrderBy(x => x!.MSHT)
                .Cast<AttendanceLogDashboardDto>()
                .ToList();

            return results;
        }

        // =====================================================
        // 2. CHI TIẾT 1 NHÂN VIÊN TRONG THÁNG - HỖ TRỢ CA ĐÊM
        // =====================================================
        public async Task<AttendanceLogDetailDto?> GetEmployeeMonthlyDetailAsync(string msnv, int year, int month)
        {
            if (month < 1 || month > 12)
                throw new ArgumentException("Month must be between 1 and 12", nameof(month));

            var employees = await employeeRepository.GetsByPropertyAsync(e => e.MSHT == msnv);
            var emp = employees.FirstOrDefault();
            if (emp == null) return null;

            var totalDaysInMonth = DateTime.DaysInMonth(year, month);

            // Lấy log bao gồm cả tháng trước/sau để tính ca đêm
            var logs = await attendanceLogRepository.GetByEmployeeAndMonthAsync(emp.MSHT, year, month);

            var position = await positionRepository.GetByPropertyAsync(p => p.Id == emp.PositionId);
            var department = await departmentRepository.GetByPropertyAsync(d => d.Id == emp.DepartmentId);
            var location = await locationRepository.GetByPropertyAsync(l => l.Id == emp.LocationId);

            var days = new List<DailyAttendanceDto>();

            for (int day = 1; day <= totalDaysInMonth; day++)
            {
                DateTime currentDate = new(year, month, day);

                // GHI CA LÀM VIỆC VÀO NGÀY CHECKOUT (ngày kết thúc ca)
                var dayLogs = logs.Where(log =>
                {
                    var checkOutDate = log.CheckOutTime?.Date ?? log.CheckInTime.Date;
                    return checkOutDate == currentDate;
                }).ToList();

                if (dayLogs.Count == 0)
                {
                    days.Add(new DailyAttendanceDto
                    {
                        Day = day,
                        Status = "-",
                        Hours = null,
                        CheckIn = "-",
                        CheckOut = "-",
                        Note = "-",
                        CheckInLatitude = null,
                        CheckInLongtitude = null,
                        CheckOutLatitude = null,
                        CheckOutLongtitude = null
                    });
                    continue;
                }

                // Tổng số giờ làm việc của các ca kết thúc trong ngày này
                double totalHours = dayLogs.Sum(log => log.WorkingHours ?? 0);

                var firstLog = dayLogs.OrderBy(l => l.CheckInTime).FirstOrDefault();
                var lastLog = dayLogs.OrderByDescending(l => l.CheckOutTime ?? DateTime.MaxValue).FirstOrDefault();

                string status = totalHours >= 8 ? "1" : totalHours >= 4 ? "0.5" : "-";

                days.Add(new DailyAttendanceDto
                {
                    Day = day,
                    Status = status,
                    Hours = Math.Round(totalHours, 2),
                    CheckIn = firstLog?.CheckInTime.ToString("HH:mm") ?? "-",
                    CheckOut = lastLog?.CheckOutTime?.ToString("HH:mm") ?? "-",
                    Note = firstLog?.Note ?? "-",
                    CheckInLatitude = firstLog?.CheckInLatitude,
                    CheckInLongtitude = firstLog?.CheckInLongitude,
                    CheckOutLatitude = lastLog?.CheckOutLatitude,
                    CheckOutLongtitude = lastLog?.CheckOutLongitude
                });
            }

            var daysWithCheckIn = logs
                .Select(l => l.CheckInTime.Date)
                .Distinct()
                .Count();

            var totalWorkdays = logs.Count(l => l.IsFullManDay == true);
            var totalAbsentDays = totalDaysInMonth - daysWithCheckIn;
            var totalHoursSum = Math.Round(logs.Sum(l => l.WorkingHours ?? 0), 1);

            return new AttendanceLogDetailDto
            {
                MSHT = emp.MSHT,
                FullName = emp.Name,
                Position = position?.Name ?? "Nhân viên",
                Department = department?.Name ?? "N/A",
                Location = location?.Name ?? "N/A",
                Month = $"{month:00}/{year}",
                TotalDaysInMonth = totalDaysInMonth,
                Workdays = totalWorkdays,
                AbsentDays = totalAbsentDays,
                TotalHours = totalHoursSum,
                Days = days
            };
        }
    }
}