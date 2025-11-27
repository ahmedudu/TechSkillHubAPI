using Microsoft.AspNetCore.Mvc;
using TechSkillHubAPI.Models;
using TechSkillHubAPI.Services;

namespace TechSkillHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly DatabaseService _db;

        public EnrollmentsController(DatabaseService db)
        {
            _db = db;
        }

        [HttpPost]
        public IActionResult Enroll([FromBody] EnrollmentRequest request)
        {
            // Check if already enrolled
            var existing = _db.Enrollments.FirstOrDefault(e =>
                e.UserId == request.UserId && e.CourseId == request.CourseId);

            if (existing != null)
            {
                return BadRequest(new { message = "Already enrolled in this course" });
            }

            var enrollment = new Enrollment
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                CourseId = request.CourseId,
                Progress = 0,
                EnrolledAt = DateTime.UtcNow
            };

            _db.Enrollments.Add(enrollment);
            return Ok(enrollment);
        }

        [HttpGet("user/{userId}")]
        public IActionResult GetUserEnrollments(Guid userId)
        {
            var enrollments = _db.Enrollments
                .Where(e => e.UserId == userId)
                .Select(e => new
                {
                    e.Id,
                    e.Progress,
                    e.EnrolledAt,
                    Course = _db.Courses.FirstOrDefault(c => c.Id == e.CourseId)
                })
                .ToList();

            return Ok(enrollments);
        }

        [HttpPut("{id}/progress")]
        public IActionResult UpdateProgress(Guid id, [FromBody] ProgressUpdate update)
        {
            var enrollment = _db.Enrollments.FirstOrDefault(e => e.Id == id);
            if (enrollment == null)
            {
                return NotFound(new { message = "Enrollment not found" });
            }

            enrollment.Progress = Math.Min(100, Math.Max(0, update.Progress));
            return Ok(enrollment);
        }

        [HttpDelete("{id}")]
        public IActionResult Unenroll(Guid id)
        {
            var enrollment = _db.Enrollments.FirstOrDefault(e => e.Id == id);
            if (enrollment == null)
            {
                return NotFound(new { message = "Enrollment not found" });
            }

            _db.Enrollments.Remove(enrollment);
            return Ok(new { message = "Unenrolled successfully" });
        }
    }

    public class EnrollmentRequest
    {
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
    }

    public class ProgressUpdate
    {
        public int Progress { get; set; }
    }
}