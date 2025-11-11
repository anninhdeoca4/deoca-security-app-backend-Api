using System;

namespace Application.DTO;

public class UpdateDepartmentRequest
{
    public required int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public double? Longitude { get; set; }
    public double? Latitude { get; set; }
}
