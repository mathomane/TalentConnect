using WeCareMauiApp.ViewModels;


namespace WeCareMauiApp.Views;

public partial class ProfilePage : ContentPage
{
    private ProfileViewModel _viewModel;

    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        // Call ViewModel's OnAppearing to refresh data
        _viewModel?.OnAppearing();
    }

    private async void OnReplayTutorialClicked(object sender, EventArgs e)
    {
        TutorialOverlayControl.ResetTutorial();
        await TutorialOverlayControl.ShowTutorial();
    }
}