using WeCare.CoreLib.Models;

namespace WeCareWebApis.Interfaces
{
    public interface IRatingService
    {
        List<Rating> GetAllRatings();
        Rating? GetRatingById(int id);
        bool RatingExists(int id);
        Rating CreateRating(Rating rating);
        void DeleteRatingById(int id);
        Rating EditRating(Rating rating);
        List<Rating> GetAllRatingsByReviewId(int reviewId);
    }
}
