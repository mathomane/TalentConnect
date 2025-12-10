using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models.DTOs
{
    public class JobDTO
    {
        public int JobId { get; set; }
        public int CustomerId { get; set; }
        public int? BookingId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Address { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        public decimal ProposedAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }

    public class CreateJobDTO
    {
        public int CustomerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Address { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        public decimal ProposedAmount { get; set; }
        public string Requirements { get; set; } = string.Empty;
    }

    public class UpdateJobDTO
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? Address { get; set; }
        public string? ServiceType { get; set; }
        public decimal? ProposedAmount { get; set; }
        public string? Status { get; set; }
        public string? Requirements { get; set; }
    }
}