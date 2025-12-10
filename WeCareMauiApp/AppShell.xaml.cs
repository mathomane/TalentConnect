using WeCareMauiApp.Views;

namespace WeCareMauiApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            RegisterRoutes();
            ConfigureTabVisibility();
        }

        public void UpdateTabVisibility() => ConfigureTabVisibility();

        private void RegisterRoutes()
        {
            Routing.RegisterRoute("JobDetail", typeof(JobDetailPage));
            Routing.RegisterRoute("WorkerDetail", typeof(WorkerDetailPage));
            Routing.RegisterRoute("Settings", typeof(SettingsPage));
            Routing.RegisterRoute("RatingsReviews", typeof(RatingsReviewsPage));
            Routing.RegisterRoute("EditProfile", typeof(EditPagexaml));
            Routing.RegisterRoute("RoleSelection", typeof(RoleSelectionPage));
            Routing.RegisterRoute("Home", typeof(HomePage));
            Routing.RegisterRoute("Activity", typeof(ActivityPage));
            Routing.RegisterRoute("PostJob", typeof(PostJobPage));
            Routing.RegisterRoute("Applications", typeof(ApplicationsPage));
            Routing.RegisterRoute("Notifications", typeof(NotificationsPage));
            Routing.RegisterRoute("Profile", typeof(ProfilePage));
            Routing.RegisterRoute("AvailableJobs", typeof(AvailableJobsPage));
            Routing.RegisterRoute("WorkerList", typeof(WorkerListPage));
            Routing.RegisterRoute("CustomerSelection", typeof(CustomerSelectionPage));
            Routing.RegisterRoute("WorkerSelection", typeof(WorkerSelectionPage));
            Routing.RegisterRoute("ServiceDetails", typeof(ServiceDetailsPage));
        }

        private void ConfigureTabVisibility()
        {
            // Get the user role
            string userRole = Preferences.Get("UserRole", "");

            // Update Activity tab title based on role
            if (ActivityTab != null)
            {
                ActivityTab.Title = (userRole == "Customer") ? "Bookings" : "Activity";
            }

            // Show Post Job tab ONLY for customers (hide for workers)
            if (PostJobTab != null)
            {
                PostJobTab.IsVisible = (userRole == "Customer");
            }

            // Workers see Available Jobs (to find jobs/customers) - Make it visible in TabBar
            if (WorkerAvailableJobsItem != null)
            {
                WorkerAvailableJobsItem.IsVisible = (userRole == "Worker");
            }
        }

        private void OnSettingsClicked(object sender, EventArgs e) => Shell.Current.GoToAsync("Settings");
        private void OnReviewsClicked(object sender, EventArgs e) => Shell.Current.GoToAsync("RatingsReviews");

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            if (await Shell.Current.DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No"))
            {
                Preferences.Remove("UserRole");
                await Shell.Current.GoToAsync("//RoleSelection");
            }
        }
    }
}
