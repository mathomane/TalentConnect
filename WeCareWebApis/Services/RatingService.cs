using WeCare.CoreLib.Models;
using WeCareWebApis.Data;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Services
{
    public class RatingService : IRatingService
    {
        private readonly WeCareDbContext _context;

        public RatingService(WeCareDbContext context)
        {
            _context = context;
        }

        public List<Rating> GetAllRatings()
        {
            return _context.Ratings.ToList();
        }

        public List<Rating> GetAllRatingsByReviewId(int reviewId)
        {
            return _context.Ratings.Where(r => r.ReviewId == reviewId).ToList();
        }

        public Rating? GetRatingById(int id)
        {
            return _context.Ratings.FirstOrDefault(r => r.RatingId == id);
        }

        public bool RatingExists(int id)
        {
            return _context.Ratings.Any(e => e.RatingId == id);
        }

        public Rating CreateRating(Rating rating)
        {
            rating.Review = null;

            _context.Ratings.Add(rating);
            _context.SaveChanges();

            return GetRatingById(rating.RatingId) ?? rating;
        }

        public void DeleteRatingById(int id)
        {
            Rating? rating = GetRatingById(id);

            if (rating != null)
            {
                _context.Ratings.Remove(rating);
                _context.SaveChanges();
            }
        }

        public Rating EditRating(Rating rating)
        {
            Rating? existingRating = GetRatingById(rating.RatingId);

            if (existingRating != null)
            {
                existingRating.ReviewId = rating.ReviewId;
                existingRating.Value = rating.Value;
                existingRating.CreatedAt = rating.CreatedAt;

                _context.SaveChanges();
                return existingRating;
            }
            return rating;
        }
    }
}
