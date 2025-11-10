namespace Infrastructure.Entities
{
    public class Position
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        // Navigation property
        public ICollection<Employee>? Employees { get; set; }
    }
}
