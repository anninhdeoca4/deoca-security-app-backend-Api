namespace Application.DTO
{
    /// <summary>
    /// DTO chi tiết chấm công 1 nhân viên trong 1 tháng
    /// </summary>
    public class AttendanceLogDetailDto
    {
        // === THÔNG TIN NHÂN VIÊN ===
        public string MSHT { get; set; } = string.Empty;
        public string MSNV { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Position { get; set; } = "Nhân viên";
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        

        // === TỔNG HỢP THÁNG ===
        public string Month { get; set; } = string.Empty; // "11/2025"
        public int TotalDaysInMonth { get; set; }         // 30
        public int Workdays { get; set; }                 // Số ngày công (1)
        public int AbsentDays { get; set; }               // Số ngày nghỉ
        public double TotalHours { get; set; }            // Tổng giờ làm

        // === CHI TIẾT NGÀY (31 phần tử tối đa) ===
        public List<DailyAttendanceDto> Days { get; set; } = new();
    }

    /// <summary>
    /// Một ngày chấm công
    /// </summary>
    public class DailyAttendanceDto
    {
        public int Day { get; set; }                    // 1, 2, ..., 30
        public string Status { get; set; } = string.Empty; // "1", "-", ""
        public double? Hours { get; set; }              // 8.5, 7.0, null
        public string? CheckIn { get; set; }            // "08:30"
        public string? CheckOut { get; set; }           // "17:45"
        public string? Note { get; set; }               // "Nghỉ phép", "Tăng ca"
        public double? CheckInLongtitude { get; set; }          // Kinh độ
        public double? CheckInLatitude { get; set; }           // Vĩ độ
        public double? CheckOutLongtitude { get; set; }          // Kinh độ
        public double? CheckOutLatitude { get; set; }           // Vĩ độ
    }
}