namespace WeCareMauiApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Load saved theme preference
            LoadThemePreference();
        }

        private void LoadThemePreference()
        {
            try
            {
                var darkModeEnabled = Preferences.Get("DarkModeEnabled", false);
                UserAppTheme = darkModeEnabled ? AppTheme.Dark : AppTheme.Light;
            }
            catch (Exception)
            {
                // If there's an error loading preferences, default to system theme
                UserAppTheme = AppTheme.Unspecified;
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var shell = new AppShell();

            // Always start at role selection to ensure proper flow
            var roleSelectionItem = shell.Items.FirstOrDefault(item =>
                item.Route == "RoleSelection");
            if (roleSelectionItem != null)
            {
                shell.CurrentItem = roleSelectionItem;
            }


            return new Window(shell);
        }
    }
}