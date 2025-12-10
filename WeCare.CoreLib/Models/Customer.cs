using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [ForeignKey("UserId")]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? Address { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Image storage - store actual image data
        public byte[]? ImageData { get; set; }
        public string? ImageFileName { get; set; }
        public string? ImageContentType { get; set; }

        // Keep the Image property for backwards compatibility (can be used for display names)
        public string Image { get; set; } = string.Empty;

        //========== Navigation Properties =============//

        //Navigation property for User
        public User? User { get; set; }

        //Navigation propety for Bookings
        public ICollection<Booking>? Bookings { get; set; } = new List<Booking>();

        //Navigation property for Job
        public ICollection<Job>? Jobs { get; set; } = new List<Job>();

        //Navigation property for Reviews
        public ICollection<Review>? Reviews { get; set; } = new List<Review>();
    }
}
