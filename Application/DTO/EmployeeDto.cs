using Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO
{
    public class EmployeeDto
    {
        public required string MSHT { get; set; }
        public required string MSNV { get; set; }

        public DateOnly StartDate { get; set; }
        public DateOnly? LeaveDate { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Position { get; set; }
        public string? Location { get; set; }
        public string? Department { get; set; }
        public int Status { get; set; }
    }
}
