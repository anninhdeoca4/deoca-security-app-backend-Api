using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO
{
    public class RegisterEmployeeDto
    {
        public string MSHT { get; set; } = string.Empty;
        public string MSNV { get; set; } = string.Empty;
        public required string Name { get; set; }
        public required string Phone { get; set; }
        public string? Email { get; set; }
        public string? AvatarUrl { get; set; }
        public required int PositionId { get; set; }
        public required int LocationId { get; set; }
        public required int DepartmentId { get; set; }
    }
}
