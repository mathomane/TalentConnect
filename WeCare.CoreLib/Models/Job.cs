using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models
{
    public class Job
    {
        [Key]
        public int JobId { get; set; }

        // Foreign Key
        [ForeignKey("CustomerId")]
        public int CustomerId { get; set; }

        [ForeignKey("bookingId")]
        public int? BookingId { get; set; }

        // Job Properties 
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;


        public string ServiceType { get; set; } = string.Empty;

        [Required]
        public decimal ProposedAmount { get; set; }

        public string Status { get; set; } = string.Empty;

        public string Requirements { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? DeletedAt { get; set; }

        // Navigation Properties
        public Customer? Customer { get; set; } 

        // One-to-One relationship with Booking
        public Booking? Booking { get; set; }

        // One-to-Many relationship with JobApplications
        public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
    }
}
