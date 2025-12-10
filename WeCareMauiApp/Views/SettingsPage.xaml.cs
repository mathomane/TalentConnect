using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnProfileTapped(object sender, EventArgs e)
    {
        await DisplayAlert("Profile", "Edit your caregiver profile and status", "OK");
    }

    private async void OnPrivacyTapped(object sender, EventArgs e)
    {
        string action = await DisplayActionSheet("Privacy Settings", "Cancel", null,
            "Last seen", "Profile Photo", "About", "Status", "Read Receipts", "Groups");

        if (action != "Cancel" && action != null)
        {
            await DisplayAlert("Privacy", $"Configure {action} privacy settings", "OK");
        }
    }
}