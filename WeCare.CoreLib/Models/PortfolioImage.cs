using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models
{
    public class PortfolioImage
    {
        [Key]
        public int PortfolioImageId { get; set; }

        [ForeignKey("WorkerId")]
        public int WorkerId { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        // Image storage - store actual image data
        public byte[]? ImageData { get; set; }
        
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Worker? Worker { get; set; }
    }
}
