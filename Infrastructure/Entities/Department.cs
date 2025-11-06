namespace Infrastructure.Entities
{
    public class Department
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public double? Longitude { get; set; }
        public double? Latitude { get; set; }
        // Navigation property
        public ICollection<Employee>? Employees { get; set; } = [];
    }
}
