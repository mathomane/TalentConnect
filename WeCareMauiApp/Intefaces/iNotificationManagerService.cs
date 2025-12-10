namespace WeCareMauiApp.Intefaces
{
    /// <summary>
    /// Interface for platform-specific notification management
    /// Implemented separately for Android, iOS, and Windows
    /// </summary>
    public interface INotificationManagerService
    {
        /// <summary>
        /// Event fired when a notification is received/tapped
        /// </summary>
        event EventHandler NotificationReceived;

        /// <summary>
        /// Send an immediate or scheduled notification
        /// </summary>
        /// <param name="title">Notification title</param>
        /// <param name="message">Notification message</param>
        /// <param name="notifyTime">Optional: Schedule for future time. If null, sends immediately</param>
        void SendNotification(string title, string message, DateTime? notifyTime = null);

        /// <summary>
        /// Handle received notification (called when user taps notification)
        /// </summary>
        /// <param name="title">Notification title</param>
        /// <param name="message">Notification message</param>
        void ReceiveNotification(string title, string message);
    }
}