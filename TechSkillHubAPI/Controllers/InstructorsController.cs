using Microsoft.AspNetCore.Mvc;
using TechSkillHubAPI.Models;
using TechSkillHubAPI.Services;

namespace TechSkillHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorsController : ControllerBase
    {
        private readonly DatabaseService _db;

        public InstructorsController(DatabaseService db)
        {
            _db = db;
        }

        // GET: api/Instructors
        [HttpGet]
        public IActionResult GetAllInstructors()
        {
            var instructors = _db.Users
                .Where(u => u.Role == "Instructor")
                .Select(i => new
                {
                    i.Id,
                    i.FirstName,
                    i.LastName,
                    i.Email,
                    i.Bio,
                    i.Expertise,
                    i.ProfileImage,
                    TotalCourses = _db.Courses.Count(c => c.InstructorId == i.Id),
                    TotalStudents = _db.Courses.Where(c => c.InstructorId == i.Id).Sum(c => c.TotalStudents)
                })
                .ToList();

            return Ok(instructors);
        }

        // GET: api/Instructors/{id}
        [HttpGet("{id}")]
        public IActionResult GetInstructorById(Guid id)
        {
            var instructor = _db.Users.FirstOrDefault(u => u.Id == id && u.Role == "Instructor");
            if (instructor == null)
            {
                return NotFound(new { message = "Instructor not found" });
            }

            var courses = _db.Courses.Where(c => c.InstructorId == id).ToList();
            var totalStudents = courses.Sum(c => c.TotalStudents);

            return Ok(new
            {
                instructor = new
                {
                    instructor.Id,
                    instructor.FirstName,
                    instructor.LastName,
                    instructor.Email,
                    instructor.Bio,
                    instructor.Expertise,
                    instructor.ProfileImage
                },
                courses,
                totalCourses = courses.Count,
                totalStudents
            });
        }

        // GET: api/Instructors/{id}/dashboard
        [HttpGet("{id}/dashboard")]
        public IActionResult GetInstructorDashboard(Guid id)
        {
            var instructor = _db.Users.FirstOrDefault(u => u.Id == id && u.Role == "Instructor");
            if (instructor == null)
            {
                return NotFound(new { message = "Instructor not found" });
            }

            var courses = _db.Courses.Where(c => c.InstructorId == id).ToList();
            var totalStudents = courses.Sum(c => c.TotalStudents);
            var totalRevenue = courses.Sum(c => c.Price * c.TotalStudents);

            var recentEnrollments = _db.Enrollments
                .Where(e => courses.Select(c => c.Id).Contains(e.CourseId))
                .OrderByDescending(e => e.EnrolledAt)
                .Take(10)
                .Select(e => new
                {
                    e.Id,
                    Student = _db.Users.FirstOrDefault(u => u.Id == e.UserId),
                    Course = _db.Courses.FirstOrDefault(c => c.Id == e.CourseId),
                    e.EnrolledAt,
                    e.Progress
                })
                .ToList();

            return Ok(new
            {
                totalCourses = courses.Count,
                publishedCourses = courses.Count(c => c.IsPublished),
                draftCourses = courses.Count(c => !c.IsPublished),
                totalStudents,
                totalRevenue,
                courses = courses.Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.Category,
                    c.IsPublished,
                    c.TotalStudents,
                    c.Price,
                    Revenue = c.Price * c.TotalStudents,
                    LessonCount = _db.Lessons.Count(l => l.CourseId == c.Id),
                    AverageRating = _db.Reviews.Where(r => r.CourseId == c.Id).Any()
                        ? _db.Reviews.Where(r => r.CourseId == c.Id).Average(r => r.Rating)
                        : 0
                }),
                recentEnrollments
            });
        }

        // PUT: api/Instructors/{id}/profile
        [HttpPut("{id}/profile")]
        public IActionResult UpdateInstructorProfile(Guid id, [FromBody] UpdateInstructorProfile profile)
        {
            var instructor = _db.Users.FirstOrDefault(u => u.Id == id && u.Role == "Instructor");
            if (instructor == null)
            {
                return NotFound(new { message = "Instructor not found" });
            }

            instructor.FirstName = profile.FirstName ?? instructor.FirstName;
            instructor.LastName = profile.LastName ?? instructor.LastName;
            instructor.Bio = profile.Bio ?? instructor.Bio;
            instructor.Expertise = profile.Expertise ?? instructor.Expertise;

            return Ok(new { message = "Profile updated successfully", instructor });
        }
    }

    public class UpdateInstructorProfile
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Bio { get; set; }
        public string? Expertise { get; set; }
    }
}