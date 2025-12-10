using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models.DTOs
{
    public class BookingDTO
    {
        public int BookingId { get; set; }
        public int JobId { get; set; }
        public int? CustomerId { get; set; }
        public int? WorkerId { get; set; }
        public int? ReviewId { get; set; }
        public DateTime? BookingDate { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Service { get; set; } = string.Empty;
        public string SpecialRequirements { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool? WorkerConfirmedAt { get; set; }
        public bool? CustomerConfirmedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateBookingDTO
    {
        public int JobId { get; set; }
        public int? CustomerId { get; set; }
        public int? WorkerId { get; set; }
        public DateTime? BookingDate { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Service { get; set; } = string.Empty;
        public string SpecialRequirements { get; set; } = string.Empty;
    }

    public class UpdateBookingDTO
    {
        public DateTime? BookingDate { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? Service { get; set; }
        public string? SpecialRequirements { get; set; }
        public string? Status { get; set; }
        public bool? WorkerConfirmedAt { get; set; }
        public bool? CustomerConfirmedAt { get; set; }
    }
}