using WeCare.CoreLib.Models;

namespace WeCareWebApis.Interfaces
{
    public interface IReviewService
    {
        List<Review> GetAllReviews();
        Review? GetReviewById(int id);
        bool ReviewExists(int id);
        Review CreateReview(Review review);
        void DeleteReviewById(int id);
        Review EditReview(Review review);
        List<Review> GetReviewsByBookingId(int bookingId);
        List<Review> GetReviewsByCustomerId(int customerId);
        List<Review> GetReviewsByWorkerId(int workerId);
    }
}
