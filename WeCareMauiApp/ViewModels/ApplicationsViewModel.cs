using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using WeCare.CoreLib.Models;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.ViewModels
{
    public class ApplicationsViewModel : BaseViewModel
    {
        private readonly IDataCacheService _dataCacheService;
        private readonly IJobApplicationApiService _jobApplicationApiService;
        private readonly IJobApiService _jobApiService;

        public ApplicationsViewModel(IDataCacheService dataCacheService, 
                                     IJobApplicationApiService jobApplicationApiService,
                                     IJobApiService jobApiService)
        {
            _dataCacheService = dataCacheService;
            _jobApplicationApiService = jobApplicationApiService;
            _jobApiService = jobApiService;
            
            Title = "Applications";
            Applications = new ObservableCollection<JobApplication>();
            
            LoadApplicationsCommand = new AsyncRelayCommand(LoadApplicationsAsync);
            AcceptApplicationCommand = new AsyncRelayCommand<JobApplication>(OnAcceptApplicationAsync);
            RejectApplicationCommand = new AsyncRelayCommand<JobApplication>(OnRejectApplicationAsync);
            RefreshCommand = new AsyncRelayCommand(LoadApplicationsAsync);
        }

        public ObservableCollection<JobApplication> Applications { get; }
        
        public IAsyncRelayCommand LoadApplicationsCommand { get; }
        public IAsyncRelayCommand<JobApplication> AcceptApplicationCommand { get; }
        public IAsyncRelayCommand<JobApplication> RejectApplicationCommand { get; }
        public IAsyncRelayCommand RefreshCommand { get; }

        public override void OnAppearing()
        {
            base.OnAppearing();
            _ = LoadApplicationsAsync();
        }

        private async Task LoadApplicationsAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                Applications.Clear();

                // Get current customer profile
                var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                if (profile is not Customer customer)
                {
                    System.Diagnostics.Debug.WriteLine("User is not a customer");
                    return;
                }

                // Get all jobs posted by this customer
                var customerJobs = await _jobApiService.GetJobsByCustomerIdAsync(customer.CustomerId);
                System.Diagnostics.Debug.WriteLine($"Found {customerJobs.Count} jobs for customer {customer.CustomerId}");

                // Get applications for each job
                foreach (var job in customerJobs)
                {
                    try
                    {
                        var jobApplications = await _jobApplicationApiService.GetByJobIdAsync(job.JobId);
                        System.Diagnostics.Debug.WriteLine($"Found {jobApplications.Count} applications for job {job.JobId}");

                        foreach (var application in jobApplications)
                        {
                            // Ensure navigation properties are populated
                            if (application.Job == null)
                            {
                                application.Job = job;
                            }

                            // Load worker details if not already loaded
                            if (application.Worker == null && application.WorkerId > 0)
                            {
                                // Worker details should be loaded from API
                                // For now, we'll rely on the API to include them
                                System.Diagnostics.Debug.WriteLine($"Worker details not loaded for WorkerId {application.WorkerId}");
                            }

                            Applications.Add(application);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error loading applications for job {job.JobId}: {ex.Message}");
                    }
                }

                System.Diagnostics.Debug.WriteLine($"Total applications loaded: {Applications.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading applications: {ex.Message}");
                await Shell.Current.DisplayAlert("Error", $"Unable to load applications: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnAcceptApplicationAsync(JobApplication? application)
        {
            if (application == null || IsBusy) return;

            try
            {
                var workerName = application.Worker != null 
                    ? $"{application.Worker.FirstName} {application.Worker.LastName}" 
                    : "this worker";

                bool confirm = await Shell.Current.DisplayAlert(
                    "Accept Application", 
                    $"Accept application from {workerName} for '{application.Job?.Title}'?", 
                    "Accept", 
                    "Cancel");

                if (!confirm) return;

                IsBusy = true;

                // TODO: Implement accept logic
                // 1. Update job status to "Assigned" or "In Progress"
                // 2. Create a booking with status "Confirmed"
                // 3. Update application status to "Accepted"
                // 4. Reject other applications for the same job
                // 5. Send notification to worker

                await Shell.Current.DisplayAlert("Success", 
                    $"Application from {workerName} has been accepted!", 
                    "OK");

                // Refresh the list
                await LoadApplicationsAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Unable to accept application: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnRejectApplicationAsync(JobApplication? application)
        {
            if (application == null || IsBusy) return;

            try
            {
                var workerName = application.Worker != null 
                    ? $"{application.Worker.FirstName} {application.Worker.LastName}" 
                    : "this worker";

                bool confirm = await Shell.Current.DisplayAlert(
                    "Reject Application", 
                    $"Reject application from {workerName}?", 
                    "Reject", 
                    "Cancel");

                if (!confirm) return;

                IsBusy = true;

                // Delete the application
                bool success = await _jobApplicationApiService.DeleteAsync(application.ApplicationId);

                if (success)
                {
                    await Shell.Current.DisplayAlert("Success", 
                        $"Application from {workerName} has been rejected.", 
                        "OK");

                    // Remove from list
                    Applications.Remove(application);
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "Unable to reject application.", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Unable to reject application: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
