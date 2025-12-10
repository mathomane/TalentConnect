using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views;

public partial class PostJobPage : ContentPage
{
    public PostJobPage(PostJobViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}