using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Entities
{
    public class Employee
    {
        public required string MSHT { get; set; }
        public required string MSNV { get; set; }
        
        public DateOnly StartDate { get; set; }
        public DateOnly? LeaveDate { get; set; }
        public required string Name { get; set; }
        public required string Phone { get; set; }
        public string? Email { get; set; }
        public string? AvatarUrl { get; set; }
        public required int PositionId { get; set; }
        public required int LocationId { get; set; }
        public required int DepartmentId { get; set; }
        public int Status { get; set; }
        //  Navigation property
        public ICollection<AttendanceLog>? AttendanceLogs { get; set; }
    }
}
