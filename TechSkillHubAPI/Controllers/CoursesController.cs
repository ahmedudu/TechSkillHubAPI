using Microsoft.AspNetCore.Mvc;
using TechSkillHubAPI.Models;
using TechSkillHubAPI.Services;

namespace TechSkillHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly DatabaseService _db;

        public CoursesController(DatabaseService db)
        {
            _db = db;
        }

        // GET: api/Courses
        [HttpGet]
        public IActionResult GetAll([FromQuery] string? category = null, [FromQuery] string? search = null)
        {
            var courses = _db.Courses.AsEnumerable();

            if (!string.IsNullOrEmpty(category))
            {
                courses = courses.Where(c => c.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(search))
            {
                courses = courses.Where(c =>
                    c.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.Description.Contains(search, StringComparison.OrdinalIgnoreCase)
                );
            }

            return Ok(courses.ToList());
        }

        // GET: api/Courses/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var course = _db.Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
            {
                return NotFound(new { message = "Course not found" });
            }

            var instructor = _db.Users.FirstOrDefault(u => u.Id == course.InstructorId);
            var reviews = _db.Reviews.Where(r => r.CourseId == id).ToList();

            return Ok(new
            {
                course,
                instructor = new { instructor?.FirstName, instructor?.LastName },
                averageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0,
                totalReviews = reviews.Count
            });
        }

        // GET: api/Courses/instructor/{instructorId}
        [HttpGet("instructor/{instructorId}")]
        public IActionResult GetInstructorCourses(Guid instructorId)
        {
            var courses = _db.Courses.Where(c => c.InstructorId == instructorId).ToList();

            var result = courses.Select(c =>
            {
                var reviews = _db.Reviews.Where(r => r.CourseId == c.Id).ToList();
                return new
                {
                    c.Id,
                    c.Title,
                    c.Description,
                    c.Category,
                    c.Level,
                    c.Price,
                    c.DurationHours,
                    c.IsPublished,
                    c.TotalStudents,
                    c.Thumbnail,
                    c.CreatedAt,
                    LessonCount = _db.Lessons.Count(l => l.CourseId == c.Id),
                    AverageRating = reviews.Any() ? reviews.Average(r => (double)r.Rating) : 0.0,
                    ReviewCount = reviews.Count
                };
            }).ToList();

            return Ok(result);
        }

        // POST: api/Courses
        [HttpPost]
        public IActionResult Create([FromBody] Course course)
        {
            course.Id = Guid.NewGuid();
            course.CreatedAt = DateTime.UtcNow;
            _db.Courses.Add(course);
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
        }

        // PUT: api/Courses/{id}
        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] Course updatedCourse)
        {
            var course = _db.Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
            {
                return NotFound(new { message = "Course not found" });
            }

            course.Title = updatedCourse.Title;
            course.Description = updatedCourse.Description;
            course.Category = updatedCourse.Category;
            course.Level = updatedCourse.Level;
            course.Price = updatedCourse.Price;
            course.DurationHours = updatedCourse.DurationHours;
            course.UpdatedAt = DateTime.UtcNow;

            return Ok(course);
        }

        // DELETE: api/Courses/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var course = _db.Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
            {
                return NotFound(new { message = "Course not found" });
            }

            _db.Courses.Remove(course);
            return Ok(new { message = "Course deleted successfully" });
        }
    }
}