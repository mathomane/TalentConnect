using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models.DTOs
{
    public class ReviewDTO
    {
        public int ReviewId { get; set; }
        public int BookingId { get; set; }
        public int? CustomerId { get; set; }
        public int? WorkerId { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateReviewDTO
    {
        public int BookingId { get; set; }
        public int? CustomerId { get; set; }
        public int? WorkerId { get; set; }
        public int Rating { get; set; }
    }

    public class UpdateReviewDTO
    {
        public int? Rating { get; set; }
    }
}