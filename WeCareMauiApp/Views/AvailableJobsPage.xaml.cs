using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views
{
    public partial class AvailableJobsPage : ContentPage
    {
        private JobListViewModel ViewModel => BindingContext as JobListViewModel;

        public AvailableJobsPage(JobListViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            // Refresh data when page appears
            if (ViewModel != null)
            {
                ViewModel.OnAppearing();
            }
        }
    }
}