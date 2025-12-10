using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareWebApis.Data;
using WeCareWebApis.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WeCareWebApis.Services
{
    public class CommentService : ICommentService
    {
        private readonly WeCareDbContext _context;

        public CommentService(WeCareDbContext context)
        {
            _context = context;
        }

        public List<Comment> GetAllComments()
        {
            return _context.Comments.ToList();
        }

        public Comment? GetCommentById(int id)
        {
            return _context.Comments.FirstOrDefault(c => c.CommentId == id);
        }

        public bool CommentExists(int id)
        {
            return _context.Comments.Any(e => e.CommentId == id);
        }

        public Comment CreateComment(Comment comment)
        {
            comment.Review = null;

            _context.Comments.Add(comment);
            _context.SaveChanges();

            return GetCommentById(comment.CommentId) ?? comment;
        }

        public void DeleteCommentById(int id)
        {
            Comment? comment = GetCommentById(id);

            if (comment != null)
            {
                _context.Comments.Remove(comment);
                _context.SaveChanges();
            }
        }

        public Comment EditComment(Comment comment)
        {
            Comment? existingComment = GetCommentById(comment.CommentId);

            if (existingComment != null)
            {
                existingComment.ReviewId = comment.ReviewId;
                existingComment.CommentText = comment.CommentText;
                existingComment.UpdatedAt = DateTime.UtcNow;

                _context.SaveChanges();
                return existingComment;
            }
            return comment;
        }

        public List<Comment> GetCommentsByReviewId(int reviewId)
        {
            return _context.Comments.Where(c => c.ReviewId == reviewId).ToList();
        }

        public List<Comment> GetCommentsByWorkerId(int workerId)
        {
            return _context.Comments
                .Include(c => c.Review)
                .Where(c => c.Review.WorkerId == workerId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
        }

        public List<ReviewCommentDTO> GetReviewCommentsByWorkerId(int workerId)
        {
            var comments = _context.Comments
                .Include(c => c.Review)
                    .ThenInclude(r => r.Customer)
                .Include(c => c.Review)
                    .ThenInclude(r => r.Booking)
                    .ThenInclude(b => b.Job)
                .Where(c => c.Review.WorkerId == workerId)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ReviewCommentDTO
                {
                    CommentId = c.CommentId,
                    ReviewId = c.ReviewId,
                    CommentText = c.CommentText,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    Rating = c.Review.Rating,
                    ReviewCreatedAt = c.Review.CreatedAt,
                    BookingId = c.Review.BookingId,
                    CustomerId = c.Review.CustomerId,
                    CustomerName = c.Review.Customer != null ? 
                        $"{c.Review.Customer.FirstName} {c.Review.Customer.LastName}" : "Anonymous",
                    CustomerInitials = c.Review.Customer != null ? 
                        $"{c.Review.Customer.FirstName.Substring(0, 1)}{c.Review.Customer.LastName.Substring(0, 1)}" : "A",
                    ServiceType = c.Review.Booking != null && c.Review.Booking.Job != null ? 
                        c.Review.Booking.Job.ServiceType : "Service",
                    ServiceDate = c.Review.Booking != null ? c.Review.Booking.StartTime : c.Review.CreatedAt
                })
                .ToList();

            return comments;
        }
    }
}
