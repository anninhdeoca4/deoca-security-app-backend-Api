using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Entities
{
    public class AttendanceLog
    {
        public required int Id { get; set; }
        // Foreign key to Employee (required)
        public required int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        // Foreign key to Department (optional)
        public required int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public required DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public long? Latitude { get; set; }
        public long? Longitude { get; set; }
        public string? Note { get; set; } = string.Empty;

        // Navigation property
        
        public ICollection<Report>? Reports { get; set; }
    }
}
