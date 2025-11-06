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
        public required int EmployeeId { get; set; }
        public required DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Note { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Report>? Reports { get; set; }
        public Employee? Employee { get; set; }
    }
}
