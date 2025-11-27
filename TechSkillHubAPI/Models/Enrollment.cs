namespace TechSkillHubAPI.Models
{
    public class Enrollment
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
        public int Progress { get; set; } = 0;
        public DateTime EnrolledAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public Guid? CurrentLessonId { get; set; }
    }
}