using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models
{
    public class Worker
    {
        [Key]
        public int WorkerId { get; set; }
      
        [ForeignKey("UserId")]
        public int UserId { get; set; } 

        [Required, MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Phone]
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required, MaxLength(2500)]
        public string Bio { get; set; } = string.Empty;
 
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;
    
        public string Skills { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsVerified { get; set; } = false;


        // Image storage - store actual image data
        public byte[]? ImageData { get; set; }
        public string? ImageFileName { get; set; }
        public string? ImageContentType { get; set; }

        // Keep the Image property for backwards compatibility (can be used for display names)
        public string Image { get; set; } = string.Empty;

        //========== Navigation Properties =============//

        //Navigation property for User
     public User? User { get; set; }

  //Navigation property for JobApplications
     public ICollection<JobApplication>? JobApplications { get; set; } = new List<JobApplication>();

  //Navigation property for Bookings
   public ICollection<Booking>? Bookings { get; set; } = new List<Booking>();

        //Navigation property for Reviews
        public ICollection<Review>? Reviews { get; set; } = new List<Review>();

        //Navigation property for PortfolioImages
  public ICollection<PortfolioImage>? PortfolioImages { get; set; } = new List<PortfolioImage>();
    }
}
