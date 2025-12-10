using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using System.Windows.Input;
using WeCareMauiApp.Services;

namespace WeCareMauiApp.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly IThemeService _themeService;
        private bool _notificationsEnabled;
        private bool _darkModeEnabled;
        private string _selectedLanguage = "English";

        public SettingsViewModel(IThemeService themeService)
        {
            _themeService = themeService;
            Title = "Settings";

            SaveSettingsCommand = new AsyncRelayCommand(OnSaveSettings);
            AboutCommand = new AsyncRelayCommand(OnAbout);
            HelpCommand = new AsyncRelayCommand(OnHelp);
            LogoutCommand = new AsyncRelayCommand(OnLogout);

            LoadSettings();
        }

        public bool NotificationsEnabled
        {
            get => _notificationsEnabled;
            set => SetProperty(ref _notificationsEnabled, value);
        }

        public bool DarkModeEnabled
        {
            get => _darkModeEnabled;
            set
            {
                if (SetProperty(ref _darkModeEnabled, value))
                {
                    OnDarkModeToggled();
                }
            }
        }

        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set => SetProperty(ref _selectedLanguage, value);
        }

        public ICommand SaveSettingsCommand { get; }
        public ICommand AboutCommand { get; }
        public ICommand HelpCommand { get; }
        public ICommand LogoutCommand { get; }

        private void LoadSettings()
        {
            // Load settings from preferences
            NotificationsEnabled = Preferences.Get("NotificationsEnabled", true);
            SelectedLanguage = Preferences.Get("SelectedLanguage", "English");

            // Load dark mode setting and sync with current theme
            var savedDarkMode = Preferences.Get("DarkModeEnabled", false);
            var currentTheme = _themeService.GetCurrentTheme();

            DarkModeEnabled = currentTheme == AppTheme.Dark ||
                             (currentTheme == AppTheme.Unspecified && savedDarkMode);
        }

        private void OnDarkModeToggled()
        {
            try
            {
                var newTheme = DarkModeEnabled ? AppTheme.Dark : AppTheme.Light;
                _themeService.SetTheme(newTheme);

                // Save preference
                Preferences.Set("DarkModeEnabled", DarkModeEnabled);
            }
            catch (Exception ex)
            {
                // Reset the toggle if theme change failed
                DarkModeEnabled = !DarkModeEnabled;
                Shell.Current.DisplayAlert("Error", $"Failed to change theme: {ex.Message}", "OK");
            }
        }

        private async Task OnSaveSettings()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                // Save settings to preferences
                Preferences.Set("NotificationsEnabled", NotificationsEnabled);
                Preferences.Set("SelectedLanguage", SelectedLanguage);
                Preferences.Set("DarkModeEnabled", DarkModeEnabled);

                await Task.Delay(500); // Brief delay for UX
                await Shell.Current.DisplayAlert("Settings", "Settings saved successfully!", "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Unable to save settings: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
                await Shell.Current.GoToAsync("..");
            }
        }

        private async Task OnAbout()
        {
            await Shell.Current.DisplayAlert("About WeCare",
                "WeCare App v1.0\n\nConnecting care providers with those in need.\n\n© 2024 M.T.C.S.V Team",
                "OK");
            try
            {

                Uri localuri = new Uri("https://10.0.2.2:7294/About");
                await Launcher.OpenAsync(localuri);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error","This error occurs when you did not include the WebApp in start up menu","OK");
                Debug.WriteLine("Website not running");
            }
        }

        private async Task OnHelp()
        {
            await Shell.Current.DisplayAlert("Help",
                "For support, please contact:\n\nsupport@wecare.com\n or visit our website: https://10.0.2.2:7294/Contact",
                "OK");

            Uri localuri = new Uri("https://10.0.2.2:7294/Contact");
            await Launcher.OpenAsync(localuri);
        }

        private async Task OnLogout()
        {
            bool confirm = await Shell.Current.DisplayAlert("Logout",
                "Are you sure you want to logout?",
                "Yes", "No");

            if (confirm)
            {
                // Clear user session but keep app settings
                var currentTheme = DarkModeEnabled;
                var currentNotifications = NotificationsEnabled;
                var currentLanguage = SelectedLanguage;

                Preferences.Clear();

                // Restore app settings
                Preferences.Set("DarkModeEnabled", currentTheme);
                Preferences.Set("NotificationsEnabled", currentNotifications);
                Preferences.Set("SelectedLanguage", currentLanguage);

                // Reset app
                Application.Current.MainPage = new AppShell();
            }
        }
    }
}