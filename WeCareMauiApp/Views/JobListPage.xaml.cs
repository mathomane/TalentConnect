using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views
{
    public partial class JobListPage : ContentPage
    {
        public JobListPage(JobListViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        private void OnBurgerMenuClicked(object sender, EventArgs e)
        {
            // Handle burger menu click
            Shell.Current.FlyoutIsPresented = true;
        }
    }
}