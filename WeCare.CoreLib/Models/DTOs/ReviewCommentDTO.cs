using System;

namespace WeCare.CoreLib.Models.DTOs
{
    public class ReviewCommentDTO
    {
        public int CommentId { get; set; }
        public int ReviewId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
  // Review information
        public int Rating { get; set; }
        public DateTime ReviewCreatedAt { get; set; }
        public int BookingId { get; set; }
  
        // Customer information (who left the review)
     public int? CustomerId { get; set; }
  public string CustomerName { get; set; } = string.Empty;
        public string CustomerInitials { get; set; } = string.Empty;
        
    // Booking/Service information
        public string ServiceType { get; set; } = string.Empty;
     public DateTime ServiceDate { get; set; }
        
        // Helper properties
     public string TimeAgo
        {
      get
  {
       var timeSpan = DateTime.UtcNow - CreatedAt;
            if (timeSpan.Days > 0)
  return $"{timeSpan.Days} day{(timeSpan.Days > 1 ? "s" : "")} ago";
     else if (timeSpan.Hours > 0)
                return $"{timeSpan.Hours} hour{(timeSpan.Hours > 1 ? "s" : "")} ago";
             else if (timeSpan.Minutes > 0)
              return $"{timeSpan.Minutes} minute{(timeSpan.Minutes > 1 ? "s" : "")} ago";
             else
                    return "Just now";
            }
        }
        
        public string StarDisplay => new string('?', Rating) + new string('?', 5 - Rating);
    }
}