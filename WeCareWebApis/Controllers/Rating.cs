using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WeCare.CoreLib.Models
{
    public class Rating
    {
        [Key]
        public int RatingId { get; set; }

        // Foreign Keys
        [ForeignKey("ReviewId")]
        public int ReviewId { get; set; }



        // Rating Properties 
        public int Value { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;



        // Navigation Property
        public Review? Review { get; set; }

    }
}

