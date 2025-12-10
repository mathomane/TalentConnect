using WeCare.CoreLib.Models;
using WeCareWebApis.Data;
using WeCareWebApis.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WeCareWebApis.Services
{
    public class ReviewService : IReviewService
    {
        private readonly WeCareDbContext _context;

        public ReviewService(WeCareDbContext context)
        {
            _context = context;
        }

        public List<Review> GetAllReviews()
        {
            return _context.Reviews
                .Include(r => r.Comments)
                .ToList();
        }

        public Review? GetReviewById(int id)
        {
            return _context.Reviews
                .Include(r => r.Comments)
                .FirstOrDefault(r => r.ReviewId == id);
        }

        public bool ReviewExists(int id)
        {
            return _context.Reviews.Any(e => e.ReviewId == id);
        }

        public Review CreateReview(Review review)
        {
            review.Booking = null;
            review.Customer = null;
            review.Worker = null;

            _context.Reviews.Add(review);
            _context.SaveChanges();

            return GetReviewById(review.ReviewId) ?? review;
        }

        public void DeleteReviewById(int id)
        {
            Review? review = GetReviewById(id);

            if (review != null)
            {
                _context.Reviews.Remove(review);
                _context.SaveChanges();
            }
        }

        public Review EditReview(Review review)
        {
            Review? existingReview = GetReviewById(review.ReviewId);

            if (existingReview != null)
            {
                existingReview.BookingId = review.BookingId;
                existingReview.CustomerId = review.CustomerId;
                existingReview.WorkerId = review.WorkerId;
                existingReview.Rating = review.Rating;
                existingReview.UpdatedAt = DateTime.UtcNow;

                _context.SaveChanges();
                return existingReview;
            }
            return review;
        }

        public List<Review> GetReviewsByBookingId(int bookingId)
        {
            return _context.Reviews.Where(r => r.BookingId == bookingId).ToList();
        }

        public List<Review> GetReviewsByCustomerId(int customerId)
        {
            return _context.Reviews.Where(r => r.CustomerId == customerId).ToList();
        }

        public List<Review> GetReviewsByWorkerId(int workerId)
        {
            return _context.Reviews
                .Include(r => r.Comments)
                .Where(r => r.WorkerId == workerId)
                .ToList();
        }
    }
}
