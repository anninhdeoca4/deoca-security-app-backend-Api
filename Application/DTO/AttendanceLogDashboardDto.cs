namespace Application.DTO
{
    public class AttendanceLogDashboardDto
    {
        public string? MSHT { get; set; }
        public string? MSNV { get; set; }
        public string? FullName { get; set; } = null;
        public string? Department { get; set; } = null;
        public string? Location { get; set; } = null;
        public string? Position { get; set; } = null;
        public int? Month { get; set; }
        public int? Year { get; set; }
        public int Workdays { get; set; } = 0;
        public int AbsentDays { get; set; } = 0;
        public double? TotalHours { get; set; }
        public int? TotalDaysInMonth { get; set; }
    }
}
