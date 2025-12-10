using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views;

public partial class JobDetailPage : ContentPage
{
    public JobDetailPage(CustomerDetailViewModel viewModel)
    {
        InitializeComponent();
 BindingContext = viewModel;
 }

 private async void OnBurgerMenuClicked(object sender, EventArgs e)
 {
        // WhatsApp-style menu options
        string action = await DisplayActionSheet("More options", "Cancel", null,
  "Settings", "Profile", "Help", "About", "Share Contact");

        switch (action)
        {
 case "Settings":
   await Shell.Current.GoToAsync("Settings");
 break;
  case "Profile":
        await DisplayAlert("Profile", "View your caregiver profile", "OK");
        break;
      case "Help":
     await DisplayAlert("Help", "Get help with WeCare", "OK");
      break;
     case "About":
         await DisplayAlert("About WeCare", "WeCare v1.0\nConnecting caregivers with those in need", "OK");
      break;
   case "Share Contact":
     await DisplayAlert("Share", "Contact shared successfully!", "OK");
       break;
        }
   }

 private async void OnBackClicked(object sender, EventArgs e)
    {
     await Shell.Current.GoToAsync("..");
    }

 private async void OnAddCustomerClicked(object sender, EventArgs e)
 {
        await DisplayAlert("New Chat", "Start a new care conversation", "OK");
    }
}