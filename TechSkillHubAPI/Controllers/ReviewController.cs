using Microsoft.AspNetCore.Mvc;
using TechSkillHubAPI.Models;
using TechSkillHubAPI.Services;

namespace TechSkillHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly DatabaseService _db;

        public ReviewsController(DatabaseService db)
        {
            _db = db;
        }

        [HttpPost]
        public IActionResult Create([FromBody] Review review)
        {
            // Check if user is enrolled
            var enrollment = _db.Enrollments.FirstOrDefault(e =>
                e.UserId == review.UserId && e.CourseId == review.CourseId);

            if (enrollment == null)
            {
                return BadRequest(new { message = "Must be enrolled to review" });
            }

            review.Id = Guid.NewGuid();
            review.CreatedAt = DateTime.UtcNow;
            _db.Reviews.Add(review);

            return Ok(review);
        }

        [HttpGet("course/{courseId}")]
        public IActionResult GetCourseReviews(Guid courseId)
        {
            var reviews = _db.Reviews
                .Where(r => r.CourseId == courseId)
                .Select(r => new
                {
                    r.Id,
                    r.Rating,
                    r.Comment,
                    r.CreatedAt,
                    User = _db.Users
                        .Where(u => u.Id == r.UserId)
                        .Select(u => new { u.FirstName, u.LastName })
                        .FirstOrDefault()
                })
                .ToList();

            return Ok(reviews);
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] Review updatedReview)
        {
            var review = _db.Reviews.FirstOrDefault(r => r.Id == id);
            if (review == null)
            {
                return NotFound(new { message = "Review not found" });
            }

            review.Rating = updatedReview.Rating;
            review.Comment = updatedReview.Comment;

            return Ok(review);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var review = _db.Reviews.FirstOrDefault(r => r.Id == id);
            if (review == null)
            {
                return NotFound(new { message = "Review not found" });
            }

            _db.Reviews.Remove(review);
            return Ok(new { message = "Review deleted successfully" });
        }
    }
}