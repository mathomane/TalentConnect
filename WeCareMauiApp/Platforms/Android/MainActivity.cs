using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp
{
    [Activity(Theme = "@style/Maui.SplashTheme",
              MainLauncher = true,
              LaunchMode = LaunchMode.SingleTop,
              ConfigurationChanges = ConfigChanges.ScreenSize |
                                   ConfigChanges.Orientation |
                                   ConfigChanges.UiMode |
                                   ConfigChanges.ScreenLayout |
                                   ConfigChanges.SmallestScreenSize |
                                   ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Handle notification when app is opened from notification
            CreateNotificationFromIntent(Intent);
        }

        protected override void OnNewIntent(Intent intent)
        {
            base.OnNewIntent(intent);

            // Handle notification when app is already running
            CreateNotificationFromIntent(intent);
        }

        /// <summary>
        /// Extract notification data from intent and handle it
        /// </summary>
        static void CreateNotificationFromIntent(Intent intent)
        {
            if (intent?.Extras != null)
            {
                string title = intent.GetStringExtra(Platforms.Android.NotificationManagerService.TitleKey);
                string message = intent.GetStringExtra(Platforms.Android.NotificationManagerService.MessageKey);

                if (!string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(message))
                {
                    var service = IPlatformApplication.Current?.Services?.GetService<INotificationManagerService>();
                    service?.ReceiveNotification(title, message);
                }
            }
        }
    }
}