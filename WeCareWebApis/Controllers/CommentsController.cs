using Microsoft.AspNetCore.Mvc;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        // GET: api/Comments
        [HttpGet]
        public IActionResult GetAllComments()
        {
            try
            {
                List<Comment> comments = _commentService.GetAllComments();

                if (comments == null)
                    return NotFound();

                return Ok(comments);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/Comments/5
        [HttpGet("{id}")]
        public IActionResult GetCommentById(int id)
        {
            try
            {
                Comment? comment = _commentService.GetCommentById(id);

                if (comment == null)
                {
                    return NotFound();
                }

                return Ok(comment);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: api/Comments/Review/5
        [HttpGet("Review/{reviewId}")]
        public IActionResult GetCommentsByReviewId(int reviewId)
        {
            try
            {
                List<Comment> comments = _commentService.GetCommentsByReviewId(reviewId);

                if (comments == null || comments.Count == 0)
                {
                    return NotFound();
                }

                return Ok(comments);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/Comments/Worker/5
        [HttpGet("Worker/{workerId}")]
        public IActionResult GetCommentsByWorkerId(int workerId)
        {
            try
            {
                var comments = _commentService.GetReviewCommentsByWorkerId(workerId);

                if (comments == null || comments.Count == 0)
                {
                    return NotFound();
                }

                return Ok(comments);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving worker comments: {ex.Message}");
            }
        }

        // PUT: api/Comments/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public IActionResult PutComment(int id, [FromBody] UpdateCommentDTO updateCommentDto)
        {
            if (updateCommentDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Comment Information Provided");
            }

            try
            {
                Comment? existingComment = _commentService.GetCommentById(id);

                if (existingComment == null)
                {
                    return NotFound();
                }

                // Update only the fields that are provided
                if (!string.IsNullOrEmpty(updateCommentDto.CommentText))
                    existingComment.CommentText = updateCommentDto.CommentText;

                existingComment.UpdatedAt = DateTime.UtcNow;

                return Ok(_commentService.EditComment(existingComment));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating comment: {ex.Message}");
            }
        }

        // POST: api/Comments
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public IActionResult PostComment([FromBody] CreateCommentDTO createCommentDto)
        {
            if (createCommentDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Comment Information Provided");
            }

            try
            {
                // Create new Comment entity from DTO
                var newComment = new Comment
                {
                    ReviewId = createCommentDto.ReviewId,
                    CommentText = createCommentDto.CommentText,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                return Ok(_commentService.CreateComment(newComment));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating comment: {ex.Message}");
            }
        }

        // DELETE: api/Comments/5
        [HttpDelete("{id}")]
        public IActionResult DeleteComment(int id)
        {
            try
            {
                Comment? comment = _commentService.GetCommentById(id);

                if (comment == null)
                {
                    return NotFound();
                }
                else
                {
                    _commentService.DeleteCommentById(id);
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
