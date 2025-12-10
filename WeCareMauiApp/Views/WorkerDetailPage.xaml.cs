using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views;

public partial class WorkerDetailPage : ContentPage
{
    public WorkerDetailPage(WorkerDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnBurgerMenuClicked(object sender, EventArgs e)
    {
        // Show flyout menu or navigate to menu page
        string action = await DisplayActionSheet("Menu", "Cancel", null, "Settings", "Profile", "Help", "About");

        switch (action)
        {
            case "Settings":
                await Shell.Current.GoToAsync("Settings");
                break;
            case "Profile":
                // TODO: Navigate to profile
                await DisplayAlert("Profile", "Navigate to profile page", "OK");
                break;
            case "Help":
                // TODO: Navigate to help
                await DisplayAlert("Help", "Navigate to help page", "OK");
                break;
            case "About":
                // TODO: Navigate to about
                await DisplayAlert("About", "WeCare v1.0", "OK");
                break;
        }
    }
}