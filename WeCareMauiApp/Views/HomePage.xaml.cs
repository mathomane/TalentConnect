using System;
using System.Diagnostics;
using System.Linq;
using WeCareMauiApp.ViewModels;
using Microsoft.Maui.ApplicationModel;

namespace WeCareMauiApp.Views;

public partial class HomePage : ContentPage
{
    private HomeViewModel _viewModel;

    public HomePage(HomeViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        // Call ViewModel's OnAppearing to refresh cached data
        _viewModel?.OnAppearing();
        
        // Show tutorial on first visit after role selection
        await Task.Delay(800); // Delay to let the page fully load
        await TutorialOverlayControl.ShowTutorial();
    }

    private async void OnProfileTapped(object sender, EventArgs e)
    {
        // Navigate to profile page
        await Shell.Current.GoToAsync("//MainTabs/Profile");
    }

    private async void OnServiceTapped(object sender, EventArgs e)
    {
        // Try to get the category from the tapped frame's gesture recognizer
        string category = string.Empty;
        if (sender is Frame frame && frame.GestureRecognizers.FirstOrDefault() is TapGestureRecognizer tgr)
        {
            category = tgr.CommandParameter as string ?? string.Empty;
        }

        if (string.IsNullOrEmpty(category))
            return;

        try
        {
            // Optional: inform the user (you can remove this DisplayAlert if not desired)
            await DisplayAlert("Opening Service",
                $"Opening '{category}' on the website...",
                "OK");

            // Build the website URI for the selected category and open it in the device browser
            var localuri = new Uri($"https://10.0.2.2:7294/Services?category={Uri.EscapeDataString(category)}");
            await Launcher.OpenAsync(localuri);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error","This error occurs when you did not include the WebApp in start up menu","OK");
            Debug.WriteLine("Website not running: " + ex.Message);
        }
    }
}