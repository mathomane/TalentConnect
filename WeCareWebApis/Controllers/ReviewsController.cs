using Microsoft.AspNetCore.Mvc;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // GET: api/Reviews
        [HttpGet]
        public IActionResult GetAllReviews()
        {
            try
            {
                List<Review> reviews = _reviewService.GetAllReviews();

                if (reviews == null)
                    return NotFound();

                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/Reviews/5
        [HttpGet("{id}")]
        public IActionResult GetReviewById(int id)
        {
            try
            {
                Review? review = _reviewService.GetReviewById(id);

                if (review == null)
                {
                    return NotFound();
                }

                return Ok(review);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: api/Reviews/Booking/5
        [HttpGet("Booking/{bookingId}")]
        public IActionResult GetReviewsByBookingId(int bookingId)
        {
            try
            {
                List<Review> reviews = _reviewService.GetReviewsByBookingId(bookingId);

                if (reviews == null || reviews.Count == 0)
                {
                    return NotFound();
                }

                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/Reviews/Customer/5
        [HttpGet("Customer/{customerId}")]
        public IActionResult GetReviewsByCustomerId(int customerId)
        {
            try
            {
                List<Review> reviews = _reviewService.GetReviewsByCustomerId(customerId);

                if (reviews == null || reviews.Count == 0)
                {
                    return NotFound();
                }

                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/Reviews/Worker/5
        [HttpGet("Worker/{workerId}")]
        public IActionResult GetReviewsByWorkerId(int workerId)
        {
            try
            {
                List<Review> reviews = _reviewService.GetReviewsByWorkerId(workerId);

                if (reviews == null || reviews.Count == 0)
                {
                    return NotFound();
                }

                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // PUT: api/Reviews/5
        [HttpPut("{id}")]
        public IActionResult PutReview(int id, [FromBody] UpdateReviewDTO updateReviewDto)
        {
            if (updateReviewDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Review Information Provided");
            }

            try
            {
                Review? existingReview = _reviewService.GetReviewById(id);

                if (existingReview == null)
                {
                    return NotFound();
                }

                // Update only the fields that are provided
                if (updateReviewDto.Rating.HasValue)
                    existingReview.Rating = updateReviewDto.Rating.Value;

                existingReview.UpdatedAt = DateTime.UtcNow;

                return Ok(_reviewService.EditReview(existingReview));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating review: {ex.Message}");
            }
        }

        // POST: api/Reviews
        [HttpPost]
        public IActionResult PostReview([FromBody] CreateReviewDTO createReviewDto)
        {
            if (createReviewDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Review Information Provided");
            }

            try
            {
                // Create new Review entity from DTO
                var newReview = new Review
                {
                    BookingId = createReviewDto.BookingId,
                    CustomerId = createReviewDto.CustomerId,
                    WorkerId = createReviewDto.WorkerId,
                    Rating = createReviewDto.Rating,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                return Ok(_reviewService.CreateReview(newReview));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating review: {ex.Message}");
            }
        }

        // DELETE: api/Reviews/5
        [HttpDelete("{id}")]
        public IActionResult DeleteReview(int id)
        {
            try
            {
                Review? review = _reviewService.GetReviewById(id);

                if (review == null)
                {
                    return NotFound();
                }
                else
                {
                    _reviewService.DeleteReviewById(id);
                    return Ok();
                }
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }
    }
}
