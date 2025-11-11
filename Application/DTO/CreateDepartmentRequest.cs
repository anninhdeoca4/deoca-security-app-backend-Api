using System;

namespace Application.DTO;

public class CreateDepartmentRequest
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public double? Longitude { get; set; }
    public double? Latitude { get; set; }
}