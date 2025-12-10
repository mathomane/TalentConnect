using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models.DTOs
{
    public class RatingDTO
    {
        public int RatingId { get; set; }
        public int ReviewId { get; set; }
        public int Value { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateRatingDTO
    {
        public int ReviewId { get; set; }
        public int Value { get; set; }
    }

    public class UpdateRatingDTO
    {
        public int? Value { get; set; }
    }
}