using Android.Content;

namespace WeCareMauiApp.Platforms.Android
{
    /// <summary>
    /// Broadcast receiver for scheduled notifications
    /// Receives alarm broadcasts and displays notifications
    /// </summary>
    [BroadcastReceiver(Enabled = true, Label = "WeCare Notifications Alarm Handler")]
    public class AlarmHandler : BroadcastReceiver
    {
        public override void OnReceive(Context context, Intent intent)
        {
            if (intent?.Extras != null)
            {
                string title = intent.GetStringExtra(NotificationManagerService.TitleKey);
                string message = intent.GetStringExtra(NotificationManagerService.MessageKey);

                // Get or create notification manager instance
                NotificationManagerService manager = NotificationManagerService.Instance ?? new NotificationManagerService();
                manager.Show(title, message);
            }
        }
    }
}