using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using WeCare.CoreLib.Models;

namespace WeCareMauiApp.ViewModels
{
    public class JobSelectionViewModel : BaseViewModel
    {
        public JobSelectionViewModel()
        {
            IsBusy = false;
            Title = "Available Jobs";
            SelectJobCommand = new AsyncRelayCommand<Job>(OnSelectJob);
            LoadJobsCommand = new RelayCommand(LoadJobs);
        }
 
        public ICommand SelectJobCommand { get; }
        public ICommand LoadJobsCommand { get; }
        
        private ObservableCollection<Job> _jobs = new ObservableCollection<Job>();
        public ObservableCollection<Job> Jobs
        {
            get => _jobs;
            set => SetProperty(ref _jobs, value);
        }

        private Job? _selectedJob;
        public Job? SelectedJob 
        { 
            get => _selectedJob;
            set => SetProperty(ref _selectedJob, value);
        }

        public async Task RefreshJobsAsync()
        {
            if (IsBusy) 
            {
                Debug.WriteLine("RefreshJobsAsync: Already busy, returning");
                return;
            }

            Debug.WriteLine("RefreshJobsAsync: Starting...");
            IsBusy = true;
            try
            {
                // TODO: Replace with actual API call when IJobService is implemented
                // var jobs = await _jobService.GetAllJobsAsync();
                
                // For now, using sample data
                var jobs = GetSampleJobs();

                Debug.WriteLine($"RefreshJobsAsync: Retrieved {jobs.Count} jobs");

                Jobs = new ObservableCollection<Job>(jobs);
                Debug.WriteLine($"RefreshJobsAsync: Set Jobs collection with {Jobs.Count} items");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error refreshing jobs: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                await Shell.Current.DisplayAlert("Error", "Unable to load jobs. Please try again.", "OK");
            }
            finally
            {
                IsBusy = false;
                Debug.WriteLine("RefreshJobsAsync: Completed");
            }
        }

        private List<Job> GetSampleJobs()
        {
            return new List<Job>
            {
                new Job
                {
                    JobId = 1,
                    Title = "Home Cleaning Service",
                    Description = "Need thorough cleaning of 3-bedroom house including kitchen, bathrooms, and living areas. Prefer eco-friendly cleaning products.",
                    ServiceType = "Cleaning",
                    Address = "New York, NY",
                    ProposedAmount = 150.00m,
                    StartTime = DateTime.Now.AddDays(2),
                    EndTime = DateTime.Now.AddDays(2).AddHours(4),
                    Status = "Available",
                    Requirements = "Experience with residential cleaning, own supplies preferred",
                    CreatedAt = DateTime.Now.AddDays(-2),
                    CustomerId = 1
                },
                new Job
                {
                    JobId = 2,
                    Title = "Garden Maintenance",
                    Description = "Regular lawn mowing, hedge trimming, and general garden upkeep needed for medium-sized backyard.",
                    ServiceType = "Gardening",
                    Address = "Los Angeles, CA",
                    ProposedAmount = 100.00m,
                    StartTime = DateTime.Now.AddDays(3),
                    EndTime = DateTime.Now.AddDays(3).AddHours(3),
                    Status = "Available",
                    Requirements = "Own gardening equipment",
                    CreatedAt = DateTime.Now.AddDays(-1),
                    CustomerId = 2
                },
                new Job
                {
                    JobId = 3,
                    Title = "Elderly Care & Companionship",
                    Description = "Companionship and light assistance needed for elderly person. Activities include reading, conversation, light meal preparation.",
                    ServiceType = "Care",
                    Address = "Chicago, IL",
                    ProposedAmount = 200.00m,
                    StartTime = DateTime.Now.AddDays(1),
                    EndTime = DateTime.Now.AddDays(1).AddHours(6),
                    Status = "Available",
                    Requirements = "Experience with elderly care, patient and friendly demeanor",
                    CreatedAt = DateTime.Now.AddHours(-12),
                    CustomerId = 3
                },
                new Job
                {
                    JobId = 4,
                    Title = "Pet Care - Dog Walking",
                    Description = "Daily dog walking and feeding while family is away on vacation. Two medium-sized dogs, very friendly.",
                    ServiceType = "Pet Care",
                    Address = "Houston, TX",
                    ProposedAmount = 75.00m,
                    StartTime = DateTime.Now.AddDays(5),
                    EndTime = DateTime.Now.AddDays(7),
                    Status = "Available",
                    Requirements = "Experience with dogs, reliable schedule",
                    CreatedAt = DateTime.Now.AddHours(-6),
                    CustomerId = 1
                },
                new Job
                {
                    JobId = 5,
                    Title = "House Painting - Living Room",
                    Description = "Interior painting needed for living room walls. All supplies will be provided. Room is approximately 15x20 feet.",
                    ServiceType = "Home Improvement",
                    Address = "Phoenix, AZ",
                    ProposedAmount = 300.00m,
                    StartTime = DateTime.Now.AddDays(4),
                    EndTime = DateTime.Now.AddDays(5),
                    Status = "Available",
                    Requirements = "Painting experience required, attention to detail",
                    CreatedAt = DateTime.Now.AddHours(-18),
                    CustomerId = 4
                }
            };
        }

        public void LoadJobs()
        {
            Task.Run(async () => await RefreshJobsAsync());
        }

        private async Task OnSelectJob(Job? job)
        {
            if (IsBusy || job == null) return;

            IsBusy = true;
            try
            {
                // Set selected job
                SelectedJob = job;

                // Store the selected job ID for use in CustomerSelectionPage if needed
                Preferences.Set("SelectedJobId", job.JobId);

                // Navigate to CustomerSelection page
                await Shell.Current.GoToAsync("CustomerSelection");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Unable to navigate: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public override void OnAppearing()
        {
            Debug.WriteLine("JobSelectionViewModel OnAppearing called");
            base.OnAppearing();

            IsBusy = false;
            SelectedJob = null;
            
            Debug.WriteLine("Starting to refresh jobs...");
            LoadJobs();
        }
    }
}