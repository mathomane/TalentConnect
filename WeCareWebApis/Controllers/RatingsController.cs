using Microsoft.AspNetCore.Mvc;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatingsController : ControllerBase
    {
        private readonly IRatingService _ratingService;

        public RatingsController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        // GET: api/Ratings
        [HttpGet]
        public IActionResult GetAllRatings()
        {
            try
            {
                List<Rating> ratings = _ratingService.GetAllRatings();

                if (ratings == null)
                    return NotFound();

                return Ok(ratings);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/Ratings/5
        [HttpGet("{id}")]
        public IActionResult GetRatingById(int id)
        {
            try
            {
                Rating? rating = _ratingService.GetRatingById(id);

                if (rating == null)
                {
                    return NotFound();
                }

                return Ok(rating);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: api/Ratings/Review/5
        [HttpGet("Review/{reviewId}")]
        public IActionResult GetRatingsByReviewId(int reviewId)
        {
            try
            {
                List<Rating> ratings = _ratingService.GetAllRatingsByReviewId(reviewId);

                if (ratings == null || ratings.Count == 0)
                {
                    return NotFound();
                }

                return Ok(ratings);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // PUT: api/Ratings/5
        [HttpPut("{id}")]
        public IActionResult PutRating(int id, [FromBody] UpdateRatingDTO updateRatingDto)
        {
            if (updateRatingDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Rating Information Provided");
            }

            try
            {
                Rating? existingRating = _ratingService.GetRatingById(id);

                if (existingRating == null)
                {
                    return NotFound();
                }

                // Update only the fields that are provided
                if (updateRatingDto.Value.HasValue)
                    existingRating.Value = updateRatingDto.Value.Value;

                return Ok(_ratingService.EditRating(existingRating));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating rating: {ex.Message}");
            }
        }

        // POST: api/Ratings
        [HttpPost]
        public IActionResult PostRating([FromBody] CreateRatingDTO createRatingDto)
        {
            if (createRatingDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Rating Information Provided");
            }

            try
            {
                // Create new Rating entity from DTO
                var newRating = new Rating
                {
                    ReviewId = createRatingDto.ReviewId,
                    Value = createRatingDto.Value,
                    CreatedAt = DateTime.UtcNow
                };

                return Ok(_ratingService.CreateRating(newRating));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating rating: {ex.Message}");
            }
        }

        // DELETE: api/Ratings/5
        [HttpDelete("{id}")]
        public IActionResult DeleteRating(int id)
        {
            try
            {
                Rating? rating = _ratingService.GetRatingById(id);

                if (rating == null)
                {
                    return NotFound();
                }
                else
                {
                    _ratingService.DeleteRatingById(id);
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
