using Microsoft.AspNetCore.Mvc;
using TechSkillHubAPI.Models;
using TechSkillHubAPI.Services;

namespace TechSkillHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly DatabaseService _db;

        public LessonsController(DatabaseService db)
        {
            _db = db;
        }

        // GET: api/Lessons/course/{courseId}
        [HttpGet("course/{courseId}")]
        public IActionResult GetCourseLessons(Guid courseId)
        {
            var lessons = _db.Lessons
                .Where(l => l.CourseId == courseId)
                .OrderBy(l => l.OrderIndex)
                .ToList();

            return Ok(lessons);
        }

        // POST: api/Lessons
        [HttpPost]
        public IActionResult CreateLesson([FromBody] Lesson lesson)
        {
            // Verify instructor owns the course
            var course = _db.Courses.FirstOrDefault(c => c.Id == lesson.CourseId);
            if (course == null)
            {
                return NotFound(new { message = "Course not found" });
            }

            lesson.Id = Guid.NewGuid();
            lesson.CreatedAt = DateTime.UtcNow;
            _db.Lessons.Add(lesson);

            return CreatedAtAction(nameof(GetCourseLessons), new { courseId = lesson.CourseId }, lesson);
        }

        // PUT: api/Lessons/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateLesson(Guid id, [FromBody] Lesson updatedLesson)
        {
            var lesson = _db.Lessons.FirstOrDefault(l => l.Id == id);
            if (lesson == null)
            {
                return NotFound(new { message = "Lesson not found" });
            }

            lesson.Title = updatedLesson.Title;
            lesson.Content = updatedLesson.Content;
            lesson.OrderIndex = updatedLesson.OrderIndex;
            lesson.DurationMinutes = updatedLesson.DurationMinutes;

            return Ok(lesson);
        }

        // DELETE: api/Lessons/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteLesson(Guid id)
        {
            var lesson = _db.Lessons.FirstOrDefault(l => l.Id == id);
            if (lesson == null)
            {
                return NotFound(new { message = "Lesson not found" });
            }

            _db.Lessons.Remove(lesson);
            return Ok(new { message = "Lesson deleted successfully" });
        }
    }
}