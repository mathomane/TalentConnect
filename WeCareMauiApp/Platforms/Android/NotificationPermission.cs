using Android;

namespace WeCareMauiApp.Platforms.Android
{
    /// <summary>
    /// Custom permission class for Android 13+ (API 33+) notification permissions
    /// Required for POST_NOTIFICATIONS permission
    /// </summary>
    public class NotificationPermission : Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions
        {
            get
            {
                var result = new List<(string androidPermission, bool isRuntime)>();

                // Android 13 (API 33) and above requires explicit notification permission
                if (OperatingSystem.IsAndroidVersionAtLeast(33))
                {
                    result.Add((Manifest.Permission.PostNotifications, true));
                }

                return result.ToArray();
            }
        }
    }
}