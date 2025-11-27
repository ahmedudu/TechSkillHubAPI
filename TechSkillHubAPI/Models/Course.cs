namespace TechSkillHubAPI.Models
{
    public class Course
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Level { get; set; } = "Beginner"; // Beginner, Intermediate, Advanced
        public decimal Price { get; set; }
        public int DurationHours { get; set; }
        public Guid InstructorId { get; set; }
        public string? Thumbnail { get; set; }
        public bool IsPublished { get; set; } = false;
        public int TotalStudents { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}