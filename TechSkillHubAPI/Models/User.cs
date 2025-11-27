namespace TechSkillHubAPI.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Role { get; set; } = "Student"; // Student or Instructor
        public string? Bio { get; set; } // Instructor bio
        public string? Expertise { get; set; } // Instructor expertise areas
        public string? ProfileImage { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}