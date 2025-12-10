using Android.App;
using Android.Content;
using Android.Graphics;
using Android.OS;
using AndroidX.Core.App;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.Platforms.Android
{
    /// <summary>
    /// Android implementation of notification service
    /// Handles local notifications for WeCare app
    /// </summary>
    public class NotificationManagerService : INotificationManagerService
    {
        const string channelId = "wecare_notifications";
        const string channelName = "WeCare Job Notifications";
        const string channelDescription = "Notifications for new jobs, applications, payments, and messages";

        public const string TitleKey = "title";
        public const string MessageKey = "message";

        bool channelInitialized = false;
        int messageId = 0;
        int pendingIntentId = 0;

        NotificationManagerCompat compatManager;

        public event EventHandler NotificationReceived;

        public static NotificationManagerService Instance { get; private set; }

        public NotificationManagerService()
        {
            if (Instance == null)
            {
                CreateNotificationChannel();
                compatManager = NotificationManagerCompat.From(
                    Platform.CurrentActivity?.ApplicationContext ?? global::Android.App.Application.Context);
                Instance = this;
            }
        }

        /// <summary>
        /// Send notification immediately or schedule for later
        /// </summary>
        public void SendNotification(string title, string message, DateTime? notifyTime = null)
        {
            if (!channelInitialized)
            {
                CreateNotificationChannel();
            }

            if (notifyTime != null && notifyTime.Value > DateTime.Now)
            {
                // Schedule notification for future
                ScheduleNotification(title, message, notifyTime.Value);
            }
            else
            {
                // Send immediately
                Show(title, message);
            }
        }

        /// <summary>
        /// Schedule notification for future delivery
        /// </summary>
        private void ScheduleNotification(string title, string message, DateTime notifyTime)
        {
            Intent intent = new Intent(
                Platform.CurrentActivity?.ApplicationContext ?? global::Android.App.Application.Context,
                typeof(AlarmHandler));
            intent.PutExtra(TitleKey, title);
            intent.PutExtra(MessageKey, message);
            intent.SetFlags(ActivityFlags.SingleTop | ActivityFlags.ClearTop);

            var pendingIntentFlags = (Build.VERSION.SdkInt >= BuildVersionCodes.S)
                ? PendingIntentFlags.CancelCurrent | PendingIntentFlags.Immutable
                : PendingIntentFlags.CancelCurrent;

            PendingIntent pendingIntent = PendingIntent.GetBroadcast(
                Platform.CurrentActivity?.ApplicationContext ?? global::Android.App.Application.Context,
                pendingIntentId++,
                intent,
                pendingIntentFlags);

            long triggerTime = GetNotifyTime(notifyTime);
            AlarmManager alarmManager = (Platform.CurrentActivity?.ApplicationContext ?? global::Android.App.Application.Context)
                .GetSystemService(Context.AlarmService) as AlarmManager;

            // Use SetExactAndAllowWhileIdle for more reliable delivery
            if (Build.VERSION.SdkInt >= BuildVersionCodes.M)
            {
                alarmManager.SetExactAndAllowWhileIdle(AlarmType.RtcWakeup, triggerTime, pendingIntent);
            }
            else
            {
                alarmManager.Set(AlarmType.RtcWakeup, triggerTime, pendingIntent);
            }
        }

        /// <summary>
        /// Handle notification when tapped
        /// </summary>
        public void ReceiveNotification(string title, string message)
        {
            var args = new NotificationEventArgs()
            {
                Title = title,
                Message = message,
            };
            NotificationReceived?.Invoke(null, args);
        }

        /// <summary>
        /// Display notification immediately
        /// </summary>
        public void Show(string title, string message)
        {
            Intent intent = new Intent(
                Platform.CurrentActivity?.ApplicationContext ?? global::Android.App.Application.Context,
                typeof(MainActivity));
            intent.PutExtra(TitleKey, title);
            intent.PutExtra(MessageKey, message);
            intent.SetFlags(ActivityFlags.SingleTop | ActivityFlags.ClearTop);

            var pendingIntentFlags = (Build.VERSION.SdkInt >= BuildVersionCodes.S)
                ? PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable
                : PendingIntentFlags.UpdateCurrent;

            PendingIntent pendingIntent = PendingIntent.GetActivity(
                Platform.CurrentActivity?.ApplicationContext ?? global::Android.App.Application.Context,
                pendingIntentId++,
                intent,
                pendingIntentFlags);

            NotificationCompat.Builder builder = new NotificationCompat.Builder(
                    Platform.CurrentActivity?.ApplicationContext ?? global::Android.App.Application.Context,
                    channelId)
                .SetContentIntent(pendingIntent)
                .SetContentTitle(title)
                .SetContentText(message)
                .SetSmallIcon(global::Android.Resource.Drawable.IcDialogInfo)
                .SetColor(global::Android.Graphics.Color.ParseColor("#20B3B0")) // WeCare teal color
                .SetPriority(NotificationCompat.PriorityHigh)
                .SetAutoCancel(true)
                .SetVibrate(new long[] { 0, 400, 200, 400 })
                .SetLights(global::Android.Graphics.Color.ParseColor("#20B3B0"), 1000, 1000);

            Notification notification = builder.Build();
            compatManager.Notify(messageId++, notification);
        }

        /// <summary>
        /// Create notification channel (Android 8.0+)
        /// </summary>
        void CreateNotificationChannel()
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            {
                var channelNameJava = new Java.Lang.String(channelName);
                var channel = new NotificationChannel(channelId, channelNameJava, NotificationImportance.High)
                {
                    Description = channelDescription
                };

                // Enable vibration
                channel.EnableVibration(true);
                channel.SetVibrationPattern(new long[] { 0, 400, 200, 400 });

                // Enable lights
                channel.EnableLights(true);
                channel.LightColor = global::Android.Graphics.Color.ParseColor("#20B3B0");

                // Set sound
                channel.SetSound(
                    global::Android.Media.RingtoneManager.GetDefaultUri(global::Android.Media.RingtoneType.Notification),
                    null);

                NotificationManager manager = (NotificationManager)(
                    Platform.CurrentActivity?.ApplicationContext ?? global::Android.App.Application.Context)
                    .GetSystemService(Context.NotificationService);
                manager.CreateNotificationChannel(channel);
                channelInitialized = true;
            }
        }

        /// <summary>
        /// Convert DateTime to Unix timestamp for AlarmManager
        /// </summary>
        long GetNotifyTime(DateTime notifyTime)
        {
            DateTime utcTime = TimeZoneInfo.ConvertTimeToUtc(notifyTime);
            double epochDiff = (new DateTime(1970, 1, 1) - DateTime.MinValue).TotalSeconds;
            long utcAlarmTime = utcTime.AddSeconds(-epochDiff).Ticks / 10000;
            return utcAlarmTime;
        }
    }
}