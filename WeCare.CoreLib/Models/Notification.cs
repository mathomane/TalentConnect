using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WeCare.CoreLib.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        // Foreign Keys
        [ForeignKey("UserId")]
        public int UserId { get; set; }

        [ForeignKey("JobId")]
        public int? JobId { get; set; }

        [ForeignKey("JobApplicationId")]
        public int? JobApplicationId { get; set; }

        // Notification Properties
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Message { get; set; } = string.Empty;

        [Required]
        public NotificationType Type { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ReadAt { get; set; }

        // Optional: Store additional data as JSON string
        public string? ActionData { get; set; }

        // Navigation Properties
        public User? User { get; set; }
        public Job? Job { get; set; }
        public JobApplication? JobApplication { get; set; }
    }

    public enum NotificationType
    {
        // Worker notifications
        NewJob = 1,
        JobAccepted = 2,
        JobRejected = 3,
        JobCompleted = 4,
        JobCancelled = 5,
        JobReminder = 6,
        PaymentReceived = 7,
        Review = 8,

        // Customer notifications
        NewApplication = 9,
        ApplicationAccepted = 10,
        ApplicationRejected = 11,
        PaymentSent = 12,
        ReviewReminder = 13,

        // Common notifications
        Message = 14,
        System = 15,
        Promotion = 16
    }
}