using Microsoft.AspNetCore.Mvc;
using TechSkillHubAPI.Services;

namespace TechSkillHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly DatabaseService _db;

        public StudentsController(DatabaseService db)
        {
            _db = db;
        }

        // GET: api/Students/{id}/dashboard
        [HttpGet("{id}/dashboard")]
        public IActionResult GetStudentDashboard(Guid id)
        {
            var student = _db.Users.FirstOrDefault(u => u.Id == id && u.Role == "Student");
            if (student == null)
            {
                return NotFound(new { message = "Student not found" });
            }

            var enrollments = _db.Enrollments.Where(e => e.UserId == id).ToList();
            var completedCourses = enrollments.Count(e => e.Progress == 100);
            var inProgressCourses = enrollments.Count(e => e.Progress > 0 && e.Progress < 100);

            var enrolledCourses = enrollments.Select(e => new
            {
                enrollment = e,
                course = _db.Courses.FirstOrDefault(c => c.Id == e.CourseId),
                instructor = _db.Users.FirstOrDefault(u =>
                    u.Id == _db.Courses.FirstOrDefault(c => c.Id == e.CourseId)!.InstructorId),
                totalLessons = _db.Lessons.Count(l => l.CourseId == e.CourseId)
            }).ToList();

            return Ok(new
            {
                student = new
                {
                    student.Id,
                    student.FirstName,
                    student.LastName,
                    student.Email,
                    student.ProfileImage
                },
                stats = new
                {
                    totalEnrolled = enrollments.Count,
                    completedCourses,
                    inProgressCourses,
                    totalHoursLearned = enrolledCourses.Sum(c =>
                        (c.course?.DurationHours ?? 0) * c.enrollment.Progress / 100)
                },
                enrolledCourses
            });
        }

        // GET: api/Students/{id}/certificates
        [HttpGet("{id}/certificates")]
        public IActionResult GetStudentCertificates(Guid id)
        {
            var completedEnrollments = _db.Enrollments
                .Where(e => e.UserId == id && e.Progress == 100)
                .Select(e => new
                {
                    e.Id,
                    Course = _db.Courses.FirstOrDefault(c => c.Id == e.CourseId),
                    CompletedDate = e.CompletedAt,
                    Instructor = _db.Users.FirstOrDefault(u =>
                        u.Id == _db.Courses.FirstOrDefault(c => c.Id == e.CourseId)!.InstructorId)
                })
                .ToList();

            return Ok(completedEnrollments);
        }
    }
}