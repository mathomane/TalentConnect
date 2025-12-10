using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace WeCareMauiApp.ViewModels
{
    public class NotificationsViewModel : BaseViewModel
    {
        private UserRole _currentUserRole;
        private int _unreadCount;

        public NotificationsViewModel()
        {
            Title = "Notifications";
            Notifications = new ObservableCollection<NotificationItem>();
            NotificationSelectedCommand = new AsyncRelayCommand<NotificationItem>(OnNotificationSelected);
            MarkAllReadCommand = new AsyncRelayCommand(OnMarkAllRead);
            ClearAllCommand = new AsyncRelayCommand(OnClearAll);

            // TODO: Get actual user role from authentication service
            // For demo purposes, toggle between roles
            _currentUserRole = UserRole.Worker; // Change to UserRole.Customer to test

            LoadNotifications();
            UpdateNotificationCounts();
        }

        public ObservableCollection<NotificationItem> Notifications { get; }
        public ICommand NotificationSelectedCommand { get; }
        public ICommand MarkAllReadCommand { get; }
        public ICommand ClearAllCommand { get; }

        public int UnreadCount
        {
            get => _unreadCount;
            set => SetProperty(ref _unreadCount, value);
        }

        public int TotalCount => Notifications.Count;

        private void LoadNotifications()
        {
            Notifications.Clear();

            if (_currentUserRole == UserRole.Worker)
            {
                LoadWorkerNotifications();
            }
            else
            {
                LoadCustomerNotifications();
            }
        }

        private void LoadWorkerNotifications()
        {
            // Notifications for domestic workers
            Notifications.Add(new NotificationItem
            {
                Id = 1,
                Title = "New Job Available",
                Message = "House cleaning job posted by Sarah M. in Sandton. R350 for 4 hours.",
                Time = DateTime.Now.AddMinutes(-10),
                Type = NotificationType.NewJob,
                IsRead = false,
                ActionData = "job_id_123"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 2,
                Title = "Job Application Accepted",
                Message = "Great news! Your application for garden maintenance at 15 Oak Street has been accepted.",
                Time = DateTime.Now.AddMinutes(-45),
                Type = NotificationType.JobAccepted,
                IsRead = false,
                ActionData = "job_id_456"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 3,
                Title = "Job Reminder",
                Message = "Don't forget: Ironing service at 23 Maple Drive tomorrow at 9:00 AM.",
                Time = DateTime.Now.AddHours(-2),
                Type = NotificationType.JobReminder,
                IsRead = true,
                ActionData = "job_id_789"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 4,
                Title = "Payment Received",
                Message = "R450 has been deposited to your account for laundry services completed on Oct 18.",
                Time = DateTime.Now.AddHours(-5),
                Type = NotificationType.PaymentReceived,
                IsRead = true,
                ActionData = "payment_id_321"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 5,
                Title = "New Review",
                Message = "Jennifer K. left you a 5-star review: 'Excellent work, very professional!'",
                Time = DateTime.Now.AddDays(-1),
                Type = NotificationType.Review,
                IsRead = true,
                ActionData = "review_id_654"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 6,
                Title = "Message from Customer",
                Message = "Michael D. sent you a message about the deep cleaning job requirements.",
                Time = DateTime.Now.AddDays(-1).AddHours(-3),
                Type = NotificationType.Message,
                IsRead = true,
                ActionData = "chat_id_987"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 7,
                Title = "Profile Verified",
                Message = "Your profile and documents have been successfully verified. You can now apply for premium jobs!",
                Time = DateTime.Now.AddDays(-2),
                Type = NotificationType.System,
                IsRead = true,
                ActionData = null
            });
        }

        private void LoadCustomerNotifications()
        {
            // Notifications for customers (job posters)
            Notifications.Add(new NotificationItem
            {
                Id = 1,
                Title = "New Job Application",
                Message = "Thandi M. applied for your house cleaning job. 4.8 rating with 52 reviews.",
                Time = DateTime.Now.AddMinutes(-15),
                Type = NotificationType.NewApplication,
                IsRead = false,
                ActionData = "application_id_111"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 2,
                Title = "Job Starting Soon",
                Message = "Your laundry service with Maria L. starts in 2 hours. Please confirm you're ready.",
                Time = DateTime.Now.AddMinutes(-30),
                Type = NotificationType.JobReminder,
                IsRead = false,
                ActionData = "job_id_222"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 3,
                Title = "Job Completed",
                Message = "Peter S. marked the garden maintenance job as completed. Please review and confirm.",
                Time = DateTime.Now.AddHours(-1),
                Type = NotificationType.JobCompleted,
                IsRead = true,
                ActionData = "job_id_333"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 4,
                Title = "Payment Processed",
                Message = "R280 payment to Linda K. has been processed successfully for ironing services.",
                Time = DateTime.Now.AddHours(-4),
                Type = NotificationType.PaymentSent,
                IsRead = true,
                ActionData = "payment_id_444"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 5,
                Title = "Worker Cancelled Job",
                Message = "Unfortunately, James T. had to cancel the window cleaning job due to an emergency.",
                Time = DateTime.Now.AddDays(-1),
                Type = NotificationType.JobCancelled,
                IsRead = true,
                ActionData = "job_id_555"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 6,
                Title = "Message from Worker",
                Message = "Anna R. sent you a message about the deep cleaning job details.",
                Time = DateTime.Now.AddDays(-1).AddHours(-5),
                Type = NotificationType.Message,
                IsRead = true,
                ActionData = "chat_id_666"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 7,
                Title = "Review Reminder",
                Message = "Don't forget to leave a review for Samuel M. for the excellent work completed last week.",
                Time = DateTime.Now.AddDays(-2),
                Type = NotificationType.ReviewReminder,
                IsRead = true,
                ActionData = "job_id_777"
            });

            Notifications.Add(new NotificationItem
            {
                Id = 8,
                Title = "Special Offer",
                Message = "Post your next job and get 15% off service fees. Offer valid until Oct 31st!",
                Time = DateTime.Now.AddDays(-3),
                Type = NotificationType.Promotion,
                IsRead = true,
                ActionData = null
            });
        }

        private async Task OnNotificationSelected(NotificationItem? notification)
        {
            if (notification == null) return;

            notification.IsRead = true;
            UpdateNotificationCounts();

            // Navigate based on notification type and user role
            string navigationMessage = GetNavigationMessage(notification);

            await Shell.Current.DisplayAlert(notification.Title,
                $"{notification.Message}\n\n{navigationMessage}", "OK");

            // TODO: Implement actual navigation
            // await NavigateToRelevantPage(notification);
        }

        private string GetNavigationMessage(NotificationItem notification)
        {
            return notification.Type switch
            {
                NotificationType.NewJob => "Navigate to: Job Details Page",
                //NotificationType.JobAccepted => "Navigate to: Job Details & Chat",
                NotificationType.NewApplication => "Navigate to: Application Review Page",
                NotificationType.JobCompleted => "Navigate to: Job Review",
                NotificationType.JobReminder => "Navigate to: Job Details & Directions",
                //NotificationType.PaymentReceived or NotificationType.PaymentSent => "Navigate to: Transaction History",
                //NotificationType.Message => "Navigate to: Chat/Messages",
                NotificationType.Review or NotificationType.ReviewReminder => "Navigate to: Reviews Page",
                NotificationType.JobCancelled => "Navigate to: Find New Workers",
                _ => "Navigate to: Relevant Page"
            };
        }

        private async Task OnMarkAllRead()
        {
            foreach (var notification in Notifications)
            {
                notification.IsRead = true;
            }
            UpdateNotificationCounts();

            await Shell.Current.DisplayAlert("Success", "All notifications marked as read", "OK");
        }

        private async Task OnClearAll()
        {
            bool confirm = await Shell.Current.DisplayAlert("Clear All Notifications",
                "Are you sure you want to clear all notifications? This action cannot be undone.",
                "Clear", "Cancel");

            if (confirm)
            {
                Notifications.Clear();
                UpdateNotificationCounts();
            }
        }

        private void UpdateNotificationCounts()
        {
            UnreadCount = Notifications.Count(n => !n.IsRead);
            OnPropertyChanged(nameof(TotalCount));
        }
    }

    public class NotificationItem : BaseViewModel
    {
        private bool _isRead;

        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime Time { get; set; }
        public NotificationType Type { get; set; }
        public string? ActionData { get; set; }

        public bool IsRead
        {
            get => _isRead;
            set => SetProperty(ref _isRead, value);
        }

        public string TimeAgo
        {
            get
            {
                var timeSpan = DateTime.Now - Time;

                if (timeSpan.TotalMinutes < 1)
                    return "Just now";
                if (timeSpan.TotalMinutes < 60)
                    return $"{(int)timeSpan.TotalMinutes}m ago";
                if (timeSpan.TotalHours < 24)
                    return $"{(int)timeSpan.TotalHours}h ago";
                if (timeSpan.TotalDays < 7)
                    return $"{(int)timeSpan.TotalDays}d ago";

                return Time.ToString("MMM dd");
            }
        }
    }

    public enum NotificationType
    {
        // Worker notifications
        NewJob,
        JobAccepted,
        JobRejected,
        JobCompleted,
        JobCancelled,
        JobReminder,
        PaymentReceived,
        Review,

        // Customer notifications
        NewApplication,
        ApplicationAccepted,
        ApplicationRejected,
        PaymentSent,
        ReviewReminder,

        // Common notifications
        Message,
        System,
        Promotion
    }

    public enum UserRole
    {
        Worker,
        Customer
    }
}