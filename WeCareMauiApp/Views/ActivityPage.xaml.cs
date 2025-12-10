using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views;

public partial class ActivityPage : ContentPage
{
    private ActivityViewModel ViewModel => BindingContext as ActivityViewModel;

    public ActivityPage(ActivityViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private void OnTabClicked(object sender, EventArgs e)
    {
        if (sender is Button button && ViewModel != null)
        {
            if (button == Tab0Button)
                ViewModel.SelectedTabIndex = 0;
            else if (button == Tab1Button)
                ViewModel.SelectedTabIndex = 1;
            else if (button == Tab2Button)
                ViewModel.SelectedTabIndex = 2;
        }
    }
}