using CommunityToolkit.Mvvm.Input;
using Plugin.LocalNotification;
using System.Windows.Input;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.ViewModels
{
    public class PostJobViewModel : BaseViewModel
    {
        private string _jobTitle;
        private string _selectedServiceType;
        private string _jobDescription;
        private string _address;
        private string _hourlyRate;
        private DateTime _startDate;
        private string _duration;
        private string _additionalNotes;
        private INotificationManagerService _notificationService;

        public PostJobViewModel(INotificationManagerService notificationService)
        {
            _notificationService = notificationService;

            Title = "Post a Job";
            _startDate = DateTime.Now.AddDays(1);
            MinimumDate = DateTime.Now;

            PostJobCommand = new AsyncRelayCommand(OnPostJob);
            CancelCommand = new AsyncRelayCommand(OnCancel);

        }

        

        public string JobTitle
        {
            get => _jobTitle;
            set => SetProperty(ref _jobTitle, value);
        }

        public string SelectedServiceType
        {
            get => _selectedServiceType;
            set => SetProperty(ref _selectedServiceType, value);
        }

        public string JobDescription
        {
            get => _jobDescription;
            set => SetProperty(ref _jobDescription, value);
        }

        public string Address
        {
            get => _address;
            set => SetProperty(ref _address, value);
        }

        public string HourlyRate
        {
            get => _hourlyRate;
            set => SetProperty(ref _hourlyRate, value);
        }

        public DateTime StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        public DateTime MinimumDate { get; }

        public string Duration
        {
            get => _duration;
            set => SetProperty(ref _duration, value);
        }

        public string AdditionalNotes
        {
            get => _additionalNotes;
            set => SetProperty(ref _additionalNotes, value);
        }

        public ICommand PostJobCommand { get; }
        public ICommand CancelCommand { get; }

        private async Task OnPostJob()
        {
            if (IsBusy) return;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(JobTitle))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter a job title", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedServiceType))
            {
                await Shell.Current.DisplayAlert("Error", "Please select a service type", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(JobDescription))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter a job description", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Address))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter an address", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(HourlyRate) || !decimal.TryParse(HourlyRate, out decimal rate) || rate <= 0)
            {
                await Shell.Current.DisplayAlert("Error", "Please enter a valid hourly rate", "OK");
                return;
            }

            IsBusy = true;
            try
            {
                // ========== ADD THIS: SEND NOTIFICATION ==========

                _notificationService?.SendNotification(
                    "✅ Job Posted Successfully!",
                    $"Your {SelectedServiceType} job for R{HourlyRate} has been posted. Workers will be notified!"
                );

                // Show success message
                await Shell.Current.DisplayAlert("Success",
                    "Your job has been posted successfully!\nWorkers will be notified about this opportunity.",
                    "OK");

                // Clear form and navigate
                ClearForm();
                await Shell.Current.GoToAsync("//MainTabs/Home");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error",
                    $"Failed to post job: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnCancel()
        {
            bool confirm = await Shell.Current.DisplayAlert("Cancel",
                "Are you sure you want to cancel? Your changes will be lost.",
                "Yes", "No");

            if (confirm)
            {
                ClearForm();
                await Shell.Current.GoToAsync("//MainTabs/Home");
            }
        }

        private void ClearForm()
        {
            JobTitle = string.Empty;
            SelectedServiceType = string.Empty;
            JobDescription = string.Empty;
            Address = string.Empty;
            HourlyRate = string.Empty;
            StartDate = DateTime.Now.AddDays(1);
            Duration = string.Empty;
            AdditionalNotes = string.Empty;
        }
    }
}