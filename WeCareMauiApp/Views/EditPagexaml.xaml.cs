using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views;

public partial class EditPagexaml : ContentPage
{
    public EditPagexaml(EditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}