 using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        // Foreign Keys
        [ForeignKey("JobId")]
        public int JobId { get; set; }

        [ForeignKey("CustomerId")]
        public int? CustomerId { get; set; }

        [ForeignKey("WorkerId")]
        public int? WorkerId { get; set; }

        [ForeignKey("ReviewId")]
        public int? ReviewId { get; set; }

        // Booking Properties 
        public DateTime? BookingDate { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Service { get; set; } = string.Empty;

        public string SpecialRequirements { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public bool? WorkerConfirmedAt { get; set; }

        public bool? CustomerConfirmedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;



        // Navigation Properties
        public Job? Job { get; set; }
        public Customer? Customer { get; set; }
        public Worker? Worker { get; set; }
        //A booking can have one review
        public Review? Review { get; set; }


    }
}