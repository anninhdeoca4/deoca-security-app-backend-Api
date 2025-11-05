namespace Infrastructure.Entities
{
    public class Report
    {
        public required int Id { get; set; }
        public required string Title { get; set; }
        public required string Content { get; set; }
        public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? ImageUrl { get; set; }
        public required int AttendanceLogId { get; set; }
        //  Navigation property
        public AttendanceLog? AttendanceLog { get; set; }
    }
}
