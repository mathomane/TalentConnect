using WeCareMauiApp.ViewModels;
using CommunityToolkit.Mvvm.Input;

namespace WeCareMauiApp.Views;

public partial class WorkerListPage : ContentPage
{
    private WorkerListViewModel? _viewModel;

    public WorkerListPage(WorkerListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;
    }

    protected override bool OnBackButtonPressed()
    {
        // Handle the back button press to navigate to HomePage
        _ = NavigateToHome();
        return true; // Prevent the default back navigation
    }

    private async Task NavigateToHome()
    {
        try
        {
            if (_viewModel?.NavigateToHomeCommand != null)
            {
                await _viewModel.NavigateToHomeCommand.ExecuteAsync(null);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Navigation failed: {ex.Message}", "OK");
        }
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