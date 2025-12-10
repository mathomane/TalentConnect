using Microsoft.Extensions.Logging;

namespace WeCareMauiApp.Services
{
    public interface IThemeService
    {
        void SetTheme(AppTheme theme);
        AppTheme GetCurrentTheme();
        void ToggleTheme();
    }

    public class ThemeService : IThemeService
    {
        private readonly ILogger<ThemeService> _logger;

        public ThemeService(ILogger<ThemeService> logger)
        {
            _logger = logger;
        }

        public void SetTheme(AppTheme theme)
        {
            try
            {
                Application.Current.UserAppTheme = theme;
                _logger?.LogInformation($"Theme set to: {theme}");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Failed to set theme");
            }
        }

        public AppTheme GetCurrentTheme()
        {
            return Application.Current?.UserAppTheme ?? AppTheme.Unspecified;
        }

        public void ToggleTheme()
        {
            var currentTheme = GetCurrentTheme();
            var newTheme = currentTheme switch
            {
                AppTheme.Light => AppTheme.Dark,
                AppTheme.Dark => AppTheme.Light,
                AppTheme.Unspecified => AppTheme.Dark,
                _ => AppTheme.Light
            };

            SetTheme(newTheme);
        }
    }
}