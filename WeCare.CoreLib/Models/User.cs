using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        //foreign keys will be in respective tables
        [ForeignKey("CustomerId")]
        public int? CustomerId { get; set; }


        [ForeignKey("WorkerId")]
        public int? WorkerId { get; set; }

        public string? address { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; }

        [Required]
        public UserRole Role { get; set; } 

        public bool IsVerified { get; set; } = false;

        //Navigation property for Customer
        public Customer? Customer { get; set; }

        //Navigation property for Worker
        public Worker? Worker { get; set; }

        //Navigation property for Location (1:1 relationship)
        public Location? Location { get; set; }
    }

    public enum UserRole
    {
        Admin,
        Customer,
        Sponsor,
        Donor,
        Worker
    }
}

