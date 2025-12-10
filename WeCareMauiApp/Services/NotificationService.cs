using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeCare.CoreLib.Models;


namespace WeCareMauiApp.Services
{
    public class NotificationService(WeCareDbContext context)
    {
        private readonly WeCareDbContext _context = context;
        private IEnumerable<object> workers;

        // ==================== WORKER NOTIFICATIONS ====================

        /// <summary>
        /// Notify all workers when a new job is posted
        /// </summary>
        public async Task NotifyWorkersOfNewJobAsync(Job job)
        {
            try
            {


                var notifications = new List<Notification>();

                foreach (var worker in workers)
                {
                    var notification = new Notification
                    {
                        //  UserId = worker.UserId,
                        JobId = job.JobId,
                        Title = "New Job Available",
                        Message = $"{job.Title} in {job.Address}. R{job.ProposedAmount:F2} - {job.ServiceType}",
                        Type = NotificationType.NewJob,
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow,
                        ActionData = job.JobId.ToString()
                    };

                    notifications.Add(notification);
                }

                if (notifications.Any())
                {
                    //    await _context.Notifications.AddRangeAsync(notifications);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine($"Error notifying workers: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Notify worker when their job application is accepted
        /// </summary>
        public async Task NotifyWorkerApplicationAcceptedAsync(int workerId, Job job)
        {
            var notification = new Notification
            {
                UserId = workerId,
                JobId = job.JobId,
                Title = "Job Application Accepted",
                Message = $"Great news! Your application for {job.Title} has been accepted.",
                Type = NotificationType.JobAccepted,
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                ActionData = job.JobId.ToString()
            };

            //    await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Notify worker when payment is received
        /// </summary>
        public async Task NotifyWorkerPaymentReceivedAsync(int workerId, decimal amount, string jobTitle)
        {
            var notification = new Notification
            {
                UserId = workerId,
                Title = "Payment Received",
                Message = $"R{amount:F2} has been deposited to your account for {jobTitle}.",
                Type = NotificationType.PaymentReceived,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            //   await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
        }

        // ==================== CUSTOMER NOTIFICATIONS ====================

        /// <summary>
        /// Notify customer when a worker applies for their job
        /// </summary>
        public async Task NotifyCustomerNewApplicationAsync(int customerId, Job job, string workerName, decimal workerRating)
        {
            var notification = new Notification
            {
                UserId = customerId,
                JobId = job.JobId,
                Title = "New Job Application",
                Message = $"{workerName} applied for your {job.Title} job. Rating: {workerRating:F1} ⭐",
                Type = NotificationType.NewApplication,
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                ActionData = job.JobId.ToString()
            };

            //  await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Notify customer when job is completed
        /// </summary>
        public async Task NotifyCustomerJobCompletedAsync(int customerId, Job job, string workerName)
        {
            var notification = new Notification
            {
                UserId = customerId,
                JobId = job.JobId,
                Title = "Job Completed",
                Message = $"{workerName} marked the {job.Title} job as completed. Please review and confirm.",
                Type = NotificationType.JobCompleted,
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                ActionData = job.JobId.ToString()
            };

            // await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Notify customer when worker cancels job
        /// </summary>
        public async Task NotifyCustomerJobCancelledAsync(int customerId, Job job, string workerName, string reason)
        {
            var notification = new Notification
            {
                UserId = customerId,
                JobId = job.JobId,
                Title = "Worker Cancelled Job",
                Message = $"Unfortunately, {workerName} had to cancel the {job.Title} job. Reason: {reason}",
                Type = NotificationType.JobCancelled,
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
                ActionData = job.JobId.ToString()
            };

            //   await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
        }

        // ==================== COMMON NOTIFICATIONS ====================

        /// <summary>
        /// Send message notification
        /// </summary>
        public async Task NotifyNewMessageAsync(int userId, string senderName, string messagePreview)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = $"Message from {senderName}",
                Message = messagePreview,
                Type = NotificationType.Message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            //  await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Send system notification
        /// </summary>
        public async Task NotifySystemMessageAsync(int userId, string title, string message)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = NotificationType.System,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            //    await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
        }






    }

    // Ensure WeCareDbContext is public to match the accessibility of NotificationService's constructor parameter
    public class WeCareDbContext
    {
        public List<Notification> Notifications { get; set; } = new();
        public IEnumerable<object> Users { get; internal set; }

        public Task<int> SaveChangesAsync()
        {
            // Simulate async save operation
            return Task.FromResult(0);
        }
    }
}
  

