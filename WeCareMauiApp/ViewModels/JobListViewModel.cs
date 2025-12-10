using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareMauiApp.Intefaces;
using WeCareMauiApp.Services;

namespace WeCareMauiApp.ViewModels
{
    public class JobListViewModel : BaseViewModel
    {
        private readonly IDataCacheService _dataCacheService;
        private readonly IBookingApiService _bookingApiService;
        private readonly IJobApiService _jobApiService;
        private readonly IJobApplicationApiService? _jobApplicationApiService;
        private readonly TestDataService _testDataService;

        private bool _isWorker;
        private bool _isApplying;
        private string _lastProposalMessage = Preferences.Get("LastProposalMessage", string.Empty);
        private bool _autoFillApplications = true;

        public JobListViewModel()
        {
            // Fallback for XAML previewer or legacy construction
            Title = "Available Jobs";
            Jobs = new ObservableCollection<Job>();
            ConfirmedBookings = new ObservableCollection<Booking>();
            ActiveJobs = new ObservableCollection<Job>();
            LoadJobsCommand = new AsyncRelayCommand(OnLoadJobs);
            LoadConfirmedBookingsCommand = new AsyncRelayCommand(OnLoadConfirmedBookings);
            RefreshCommand = new AsyncRelayCommand(OnRefreshAll);
            JobSelectedCommand = new AsyncRelayCommand<Job>(OnJobSelected);
            ApplyForJobCommand = new AsyncRelayCommand<Job>(OnApplyForJob, CanApplyForJob);
            SettingsCommand = new AsyncRelayCommand(OnSettings);
            _testDataService = new TestDataService();

            // Try to infer role from preferences when DI not available
            var rolePref = Preferences.Get("UserRole", "");
            _isWorker = string.Equals(rolePref, "Worker", StringComparison.OrdinalIgnoreCase);

            _ = Task.Run(async () =>
            {
                if (_isWorker)
                {
                    await OnLoadJobs(); // Workers see posted jobs
                }
                else
                {
                    await OnLoadConfirmedBookings(); // Customers see confirmed bookings
                }
            });
        }

        // Preferred DI constructor
        public JobListViewModel(IDataCacheService dataCacheService, IBookingApiService bookingApiService, IJobApiService jobApiService, IJobApplicationApiService? jobApplicationApiService = null)
        {
            _dataCacheService = dataCacheService;
            _bookingApiService = bookingApiService;
            _jobApiService = jobApiService;
            _jobApplicationApiService = jobApplicationApiService;
            _testDataService = new TestDataService();

            Title = "Available Jobs";
            Jobs = new ObservableCollection<Job>();
            ConfirmedBookings = new ObservableCollection<Booking>();
            ActiveJobs = new ObservableCollection<Job>();
            LoadJobsCommand = new AsyncRelayCommand(OnLoadJobs);
            LoadConfirmedBookingsCommand = new AsyncRelayCommand(OnLoadConfirmedBookings);
            RefreshCommand = new AsyncRelayCommand(OnRefreshAll);
            JobSelectedCommand = new AsyncRelayCommand<Job>(OnJobSelected);
            ApplyForJobCommand = new AsyncRelayCommand<Job>(OnApplyForJob, CanApplyForJob);
            SettingsCommand = new AsyncRelayCommand(OnSettings);

            var role = _dataCacheService?.GetCurrentUserRole();
            _isWorker = role.HasValue && role.Value == WeCare.CoreLib.Models.UserRole.Worker;

            _ = Task.Run(async () =>
            {
                if (_isWorker)
                {
                    await OnLoadJobs(); // Workers see posted jobs
                }
                else
                {
                    await OnLoadConfirmedBookings(); // Customers see confirmed bookings
                }
            });
        }

        public ObservableCollection<Job> Jobs { get; }
        public ObservableCollection<Booking> ConfirmedBookings { get; }
        public ObservableCollection<Job> ActiveJobs { get; }
        public bool HasConfirmed => ConfirmedBookings?.Count > 0;

        public bool IsWorker => _isWorker;
        public bool IsCustomer => !_isWorker;

        public bool IsApplying
        {
            get => _isApplying;
            set
            {
                if (SetProperty(ref _isApplying, value))
                {
                    OnPropertyChanged(nameof(CanApply));
                    (ApplyForJobCommand as AsyncRelayCommand<Job>)?.NotifyCanExecuteChanged();
                }
            }
        }

        public bool CanApply => IsWorker && !IsApplying && !IsBusy;
        private bool CanApplyForJob(Job? job) => CanApply && job != null;

        public bool AutoFillApplications
        {
            get => _autoFillApplications;
            set => SetProperty(ref _autoFillApplications, value);
        }

        public string LastProposalMessage
        {
            get => _lastProposalMessage;
            private set
            {
                if (SetProperty(ref _lastProposalMessage, value))
                    Preferences.Set("LastProposalMessage", value);
            }
        }

        public ICommand LoadJobsCommand { get; }
        public ICommand LoadConfirmedBookingsCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand JobSelectedCommand { get; }
        public ICommand SettingsCommand { get; }
        public IAsyncRelayCommand<Job> ApplyForJobCommand { get; }

        private async Task OnLoadJobs()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                Jobs.Clear();
                ActiveJobs.Clear();

                List<Job> allJobs = new();

                // Try to get jobs from API
                if (_jobApiService != null)
                {
                    try
                    {
                        allJobs = await _jobApiService.GetAllJobsAsync();
                        System.Diagnostics.Debug.WriteLine($"Loaded {allJobs.Count} jobs from API");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"API failed, using sample data: {ex.Message}");
                        allJobs = GetSampleJobs();
                    }
                }
                else
                {
                    // Fallback to sample data
                    allJobs = GetSampleJobs();
                }

                // Filter for Open jobs (available for workers to apply)
                var availableJobs = allJobs
                    .Where(j => string.Equals(j.Status, "Open", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(j => j.CreatedAt)
                    .ToList();

                System.Diagnostics.Debug.WriteLine($"Found {availableJobs.Count} open jobs");

                foreach (var job in availableJobs)
                {
                    Jobs.Add(job);
                    ActiveJobs.Add(job);
                }

                System.Diagnostics.Debug.WriteLine($"Displaying {ActiveJobs.Count} available jobs for workers");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Unable to load jobs: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnLoadConfirmedBookings()
        {
            if (IsBusy) return;
            
            IsBusy = true;
            try
            {
                // Clear collections first
                ActiveJobs.Clear();
                ConfirmedBookings.Clear();
                
                // Try resolve current profile
                var (user, profile) = _dataCacheService?.GetCurrentUserProfile() ?? (null, null);

                List<Booking> bookings = new();

                if (profile is Worker worker)
                {
                    _isWorker = true;
                    // Workers should not use this method - they see posted jobs
                    System.Diagnostics.Debug.WriteLine("Worker detected - should use OnLoadJobs instead");
                    await OnLoadJobs();
                    return;
                }
                else if (profile is Customer customer)
                {
                    _isWorker = false;
                    // Customers see their confirmed bookings
                    try
                    {
                        if (_bookingApiService != null)
                        {
                            bookings = await _bookingApiService.GetBookingsByCustomerIdAsync(customer.CustomerId);
                            System.Diagnostics.Debug.WriteLine($"Loaded {bookings.Count} bookings from API for customer {customer.CustomerId}");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"API failed, using test data: {ex.Message}");
                        bookings = _testDataService.GetTestBookings(customer.CustomerId, isCustomer: true);
                    }
                }

                // Filter for ONLY Confirmed status bookings
                var confirmed = bookings
                    .Where(b => string.Equals(b.Status, "Confirmed", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(b => b.StartTime)
                    .ToList();

                System.Diagnostics.Debug.WriteLine($"Found {confirmed.Count} confirmed bookings for customer");

                foreach (var b in confirmed)
                {
                    ConfirmedBookings.Add(b);
                }
                
                OnPropertyChanged(nameof(HasConfirmed));
                OnPropertyChanged(nameof(IsWorker));
                OnPropertyChanged(nameof(IsCustomer));

                // Populate ActiveJobs with confirmed bookings for customers
                foreach (var b in confirmed)
                {
                    // Synthesize a Job model for UI consistency when b.Job is not populated
                    var job = b.Job ?? new Job
                    {
                        JobId = b.JobId,
                        Title = b.Service,
                        Description = b.SpecialRequirements,
                        Address = "",
                        ProposedAmount = 0,
                        StartTime = b.StartTime,
                        EndTime = b.EndTime,
                        Status = b.Status
                    };
                    ActiveJobs.Add(job);
                }

                System.Diagnostics.Debug.WriteLine($"Displaying {ActiveJobs.Count} confirmed bookings for customer");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading confirmed bookings: {ex.Message}");
                await Shell.Current.DisplayAlert("Error", $"Unable to load confirmed jobs: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnRefreshAll()
        {
            if (_isWorker)
            {
                await OnLoadJobs();
            }
            else
            {
                await OnLoadConfirmedBookings();
            }
        }

        private async Task OnJobSelected(Job? job)
        {
            if (job == null || IsBusy) return;

            IsBusy = true;
            try
            {
                await Shell.Current.GoToAsync($"JobDetail?jobId={job.JobId}");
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

        private async Task OnApplyForJob(Job? job)
        {
            if (job == null || !CanApply) return;
            
            try
            {
                IsApplying = true;
                var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                if (user == null || profile is not Worker worker)
                {
                    await Shell.Current.DisplayAlert("Error", "Worker profile not found in cache.", "OK");
                    return;
                }

                if (_jobApplicationApiService == null)
                {
                    await Shell.Current.DisplayAlert("Unavailable", "Application service not available.", "OK");
                    return;
                }

                string proposal = BuildAutoProposal(worker, job);
                decimal? proposedRate = job.ProposedAmount > 0 ? job.ProposedAmount : null;

                if (!AutoFillApplications)
                {
                    await Shell.Current.DisplayAlert("Disabled", "Auto-fill is turned off.", "OK");
                    return;
                }

                bool confirm = await Shell.Current.DisplayAlert("Apply", $"Send application for '{job.Title}' with auto-filled message?", "Send", "Cancel");
                if (!confirm) return;

                IsBusy = true;
                (ApplyForJobCommand as AsyncRelayCommand<Job>)?.NotifyCanExecuteChanged();

                var dto = new CreateJobApplicationDTO
                {
                    JobId = job.JobId,
                    WorkerId = worker.WorkerId,
                    ProposalMessage = proposal,
                    ProposedRate = proposedRate
                };

                var result = await _jobApplicationApiService.CreateAsync(dto);
                if (result != null)
                {
                    LastProposalMessage = proposal;
                    await Shell.Current.DisplayAlert("Success", "Auto-filled application sent successfully!", "OK");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "Failed to send application. Please try again.", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
                IsApplying = false;
                (ApplyForJobCommand as AsyncRelayCommand<Job>)?.NotifyCanExecuteChanged();
            }
        }

        private string BuildAutoProposal(Worker worker, Job job)
        {
            if (!string.IsNullOrWhiteSpace(LastProposalMessage) && LastProposalMessage.Length >= 10)
                return LastProposalMessage;

            var sb = new StringBuilder();
            sb.Append("Hello, I would like to assist with your ");
            if (!string.IsNullOrWhiteSpace(job.ServiceType)) 
                sb.Append(job.ServiceType.ToLowerInvariant()).Append(" job"); 
            else 
                sb.Append("job");
            sb.Append(". ");
            
            if (!string.IsNullOrWhiteSpace(worker.Skills))
            {
                var skills = worker.Skills.Length > 80 ? worker.Skills.Substring(0, 80) + "..." : worker.Skills;
                sb.Append("My relevant skills: ").Append(skills).Append(". ");
            }
            
            if (!string.IsNullOrWhiteSpace(worker.Bio))
            {
                var bioSnippet = worker.Bio.Length > 120 ? worker.Bio.Substring(0, 120) + "..." : worker.Bio;
                sb.Append(bioSnippet).Append(" ");
            }
            
            sb.Append("I am available at the proposed time.");
            var message = sb.ToString().Trim();
            if (message.Length < 10) message = "I am available and experienced.";
            return message;
        }

        private async Task OnSettings()
        {
            await Shell.Current.GoToAsync("Settings");
        }

        private List<Job> GetSampleJobs()
        {
            return new List<Job>
            {
                new Job
                {
                    JobId = 1,
                    Title = "Home Cleaning",
                    Description = "Need thorough cleaning of 3-bedroom house",
                    ServiceType = "Cleaning",
                    Address = "Gardens, Cape Town",
                    ProposedAmount = 150.00m,
                    StartTime = DateTime.Now.AddDays(2),
                    EndTime = DateTime.Now.AddDays(2).AddHours(4),
                    Status = "Open",
                    CreatedAt = DateTime.Now.AddDays(-2)
                },
                new Job
                {
                    JobId = 2,
                    Title = "Garden Maintenance",
                    Description = "Lawn mowing and hedge trimming required",
                    ServiceType = "Gardening",
                    Address = "Constantia, Cape Town",
                    ProposedAmount = 100.00m,
                    StartTime = DateTime.Now.AddDays(3),
                    EndTime = DateTime.Now.AddDays(3).AddHours(4),
                    Status = "Open",
                    CreatedAt = DateTime.Now.AddDays(-1)
                },
                new Job
                {
                    JobId = 3,
                    Title = "Elderly Care",
                    Description = "Companionship and light assistance needed",
                    ServiceType = "Care",
                    Address = "Claremont, Cape Town",
                    ProposedAmount = 200.00m,
                    StartTime = DateTime.Now.AddDays(1),
                    EndTime = DateTime.Now.AddDays(1).AddHours(6),
                    Status = "Open",
                    CreatedAt = DateTime.Now.AddHours(-12)
                },
                new Job
                {
                    JobId = 4,
                    Title = "Pet Care",
                    Description = "Dog walking and feeding while away",
                    ServiceType = "Pet Care",
                    Address = "Camps Bay, Cape Town",
                    ProposedAmount = 75.00m,
                    StartTime = DateTime.Now.AddDays(5),
                    EndTime = DateTime.Now.AddDays(7),
                    Status = "Open",
                    CreatedAt = DateTime.Now.AddHours(-6)
                }
            };
        }
    }
}