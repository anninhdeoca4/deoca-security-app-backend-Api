using System;
using System.Collections.Generic;
namespace Infrastructure.Entities
{
    public class AttendanceLog
    {
        public int Id { get; set; }
        public required int EmployeeId { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public double? CheckInLatitude { get; set; }
        public double? CheckInLongitude { get; set; }
        public double? CheckOutLatitude { get; set; }
        public double? CheckOutLongitude { get; set; }
        public string? On_site_Evidence_Image_Url { get; set; }
        public string? Off_site_Evidence_Image_Url { get; set; }
        public string? Note { get; set; } = string.Empty;
        public double? WorkingHours { get; set; }
        public bool IsFullManDay { get; set; }
        // Navigation property  
        public ICollection<Report>? Reports { get; set; }
        public Employee? Employee { get; set; }
    }
}
