using System;

namespace Application.DTO
{
    public class CreateEmployeeRequest
    {
        public required string MSHT { get; set; } = string.Empty;
        public required string MSNV { get; set; } = string.Empty;
        public required string Name { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public DateOnly? LeaveDate { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? AvatarUrl { get; set; }
        public required int PositionId { get; set; }
        public required int LocationId { get; set; }
        public required int DepartmentId { get; set; }
        public int Status { get; set; } = 1;
    }
}

