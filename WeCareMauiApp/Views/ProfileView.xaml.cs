using System;
using System.Diagnostics;
using Microsoft.Maui.Controls;

namespace WeCareMauiApp.Views
{
    public partial class ProfileView : BasePage
    {
        public ProfileView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private async void OnEditProfileTapped(object sender, EventArgs e)
        {
            try
            {
                await Shell.Current.DisplayAlert("Edit Profile", "Navigate to edit profile.", "OK");
                // TODO: navigate to Edit page when route is available
                // await Shell.Current.GoToAsync("//MainTabs/Edit");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("OnEditProfileTapped error: " + ex.Message);
            }
        }

        private async void OnAvailabilityTapped(object sender, EventArgs e)
        {
            await Shell.Current.DisplayAlert("Availability", "Open availability settings.", "OK");
        }

        private async void OnReviewsTapped(object sender, EventArgs e)
        {
            await Shell.Current.DisplayAlert("Reviews", "Show reviews page.", "OK");
        }

        private async void OnChangeSettingsTapped(object sender, EventArgs e)
        {
            await Shell.Current.DisplayAlert("Settings", "Open settings page.", "OK");
        }

        private async void OnHelpTapped(object sender, EventArgs e)
        {
            await Shell.Current.DisplayAlert("Help & Support", "Contact support at support@wecare.com", "OK");
        }
    }
}
