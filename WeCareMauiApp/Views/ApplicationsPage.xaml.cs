using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views
{
    public partial class ApplicationsPage : ContentPage
    {
        public ApplicationsPage(ApplicationsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is ApplicationsViewModel viewModel)
            {
                viewModel.OnAppearing();
            }
        }
    }
}
