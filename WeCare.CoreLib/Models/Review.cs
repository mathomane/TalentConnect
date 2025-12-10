using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace WeCare.CoreLib.Models
{
    public  class Review
    {
        [Key]
        public int ReviewId { get; set; }

        // Foreign Keys
        [ForeignKey("BookingId")]
        public int BookingId { get; set; }

        [ForeignKey("CustomerId")]
        public int? CustomerId { get; set; }

        [ForeignKey("WorkerId")]
        public int? WorkerId { get; set; }



        // Review Properties 
        public int Rating { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }



        // Navigation Properties
        public Booking? Booking { get; set; }
        public Customer? Customer { get; set; }
        public Worker? Worker { get; set; }



        // Collection Navigation
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    }
}
