using System;

namespace Infrastructure.Entities;

public class Location
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    // Navigation property 
    public ICollection<Employee>? Employees { get; set; }
}
