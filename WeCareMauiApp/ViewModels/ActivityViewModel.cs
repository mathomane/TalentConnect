using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using System.Linq;
using System.Threading.Tasks;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.ViewModels
{
    public class ActivityViewModel : BaseViewModel
    {
        private readonly IDataCacheService _dataCacheService;
        private readonly IBookingApiService _bookingApiService;
        private readonly IJobApplicationApiService? _jobApplicationApiService;
        private readonly IJobApiService? _jobApiService;

        private int _selectedTabIndex;
        private string _userRole;
        private bool _isApplying;
        private string _lastProposalMessage = Preferences.Get("LastProposalMessage", string.Empty);

        // Per-tab caches to restore items when revisiting a tab
        private List<Job>? _upcomingCache;
        private List<Job>? _activeCache;
        private List<Job>? _completedJobsCache;
        private List<Booking>? _completedBookingsCache;
        private List<JobApplication>? _applicationsCache;

        private bool _autoFillApplications = true;
        public bool AutoFillApplications
        {
            get => _autoFillApplications;
            set => SetProperty(ref _autoFillApplications, value);
        }

        public ActivityViewModel(IDataCacheService dataCacheService,
                                 IBookingApiService bookingApiService,
                                 IJobApplicationApiService? jobApplicationApiService = null,
                                 IJobApiService? jobApiService = null)
        {
            _dataCacheService = dataCacheService;
            _bookingApiService = bookingApiService;
            _jobApplicationApiService = jobApplicationApiService;
            _jobApiService = jobApiService;
            Title = "Activity";
            _userRole = Preferences.Get("UserRole", "Customer");

            UpcomingJobs = new ObservableCollection<Job>();
            ActiveJobs = new ObservableCollection<Job>();
            CompletedJobs = new ObservableCollection<Job>();
            CompletedBookings = new ObservableCollection<Booking>();
            JobApplications = new ObservableCollection<JobApplication>();
            Activities = new ObservableCollection<ActivityItem>();

            FilterCommand = new AsyncRelayCommand<string>(OnFilterAsync);
            ActivitySelectedCommand = new AsyncRelayCommand<ActivityItem>(OnActivitySelectedAsync);
            JobSelectedCommand = new AsyncRelayCommand<Job>(OnJobSelectedAsync);
            ApplyForJobCommand = new AsyncRelayCommand<Job>(OnApplyForJobAsync, CanApplyForJob);
            AcceptApplicationCommand = new AsyncRelayCommand<JobApplication>(OnAcceptApplicationAsync);
            RejectApplicationCommand = new AsyncRelayCommand<JobApplication>(OnRejectApplicationAsync);
            ViewApplicationDetailsCommand = new AsyncRelayCommand<JobApplication>(OnViewApplicationDetailsAsync);

            LoadActivities();
            
            // Don't call async methods in constructor - they will be loaded in OnAppearing
        }

        public string UserRole
        {
            get => _userRole;
            set => SetProperty(ref _userRole, value);
        }

        public bool IsCustomer => UserRole == "Customer";
        public bool IsWorker => UserRole == "Worker";

        public bool IsApplying
        {
            get => _isApplying;
            set
            {
                if (SetProperty(ref _isApplying, value))
                {
                    OnPropertyChanged(nameof(CanApply));
                    ApplyForJobCommand.NotifyCanExecuteChanged();
                }
            }
        }

        public bool CanApply => IsWorker && !IsApplying && !IsBusy;
        private bool CanApplyForJob(Job? job) => CanApply && job != null;

        public string LastProposalMessage
        {
            get => _lastProposalMessage;
            private set
            {
                if (SetProperty(ref _lastProposalMessage, value))
                    Preferences.Set("LastProposalMessage", value);
            }
        }

        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set
            {
                if (value == _selectedTabIndex) return;
                if (SetProperty(ref _selectedTabIndex, value))
                {
                    ClearInactiveTabData();
                    RestoreActiveTabData(_selectedTabIndex);
                }
            }
        }

        public ObservableCollection<Job> UpcomingJobs { get; }
        public ObservableCollection<Job> ActiveJobs { get; }
        public ObservableCollection<Job> CompletedJobs { get; }
        public ObservableCollection<Booking> CompletedBookings { get; }
        public ObservableCollection<JobApplication> JobApplications { get; }
        public ObservableCollection<ActivityItem> Activities { get; }

        public IRelayCommand FilterCommand { get; }
        public IRelayCommand ApplyForJobCommand { get; }
        public IRelayCommand ActivitySelectedCommand { get; }
        public IRelayCommand JobSelectedCommand { get; }
        public IAsyncRelayCommand<JobApplication> AcceptApplicationCommand { get; }
        public IAsyncRelayCommand<JobApplication> RejectApplicationCommand { get; }
        public IAsyncRelayCommand<JobApplication> ViewApplicationDetailsCommand { get; }

        private async Task OnApplyForJobAsync(Job? job)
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
                ApplyForJobCommand.NotifyCanExecuteChanged();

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
                    await Shell.Current.DisplayAlert("Success", "Auto-filled application sent.", "OK");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "Failed to send application.", "OK");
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
                ApplyForJobCommand.NotifyCanExecuteChanged();
            }
        }

        private string BuildAutoProposal(Worker worker, Job job)
        {
            if (!string.IsNullOrWhiteSpace(LastProposalMessage) && LastProposalMessage.Length >= 10)
                return LastProposalMessage;

            var sb = new StringBuilder();
            sb.Append("Hello, I would like to assist with your ");
            if (!string.IsNullOrWhiteSpace(job.ServiceType)) sb.Append(job.ServiceType.ToLowerInvariant()).Append(" job"); else sb.Append("job");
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

        private async Task OnFilterAsync(string? filter) => await Shell.Current.DisplayAlert("Filter", $"Filtering by: {filter}", "OK");

        private async Task OnActivitySelectedAsync(ActivityItem? activity)
        {
            if (activity == null) return;
            activity.IsRead = true;
            OnPropertyChanged(nameof(Activities));
            await Shell.Current.DisplayAlert("Activity", activity.Description, "OK");
        }

        private async Task OnJobSelectedAsync(Job? job)
        {
            if (job == null) return;
            string action = IsWorker ? "View Job Details" : "View Booking Details";
            await Shell.Current.DisplayAlert(action, job.Description, "OK");
        }

        private async Task LoadBookingsByStatus()
        {
            if (IsBusy) return;
            
            try
            {
                IsBusy = true;
                
                var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                List<Booking> allBookings = new List<Booking>();

                if (profile is Worker worker)
                {
                    try
                    {
                        allBookings = await _bookingApiService.GetBookingsByWorkerIdAsync(worker.WorkerId);
                        System.Diagnostics.Debug.WriteLine($"Loaded {allBookings.Count} bookings for worker {worker.WorkerId}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"API call failed: {ex.Message}");
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            await Shell.Current.DisplayAlert("Error", $"Failed to load worker bookings: {ex.Message}", "OK");
                        });
                        return;
                    }
                }
                else if (profile is Customer customer)
                {
                    try
                    {
                        allBookings = await _bookingApiService.GetBookingsByCustomerIdAsync(customer.CustomerId);
                        System.Diagnostics.Debug.WriteLine($"Loaded {allBookings.Count} bookings for customer {customer.CustomerId}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"API call failed: {ex.Message}");
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            await Shell.Current.DisplayAlert("Error", $"Failed to load customer bookings: {ex.Message}", "OK");
                        });
                        return;
                    }
                }

                // Filter bookings by status
                var pendingBookings = allBookings
                    .Where(b => string.Equals(b.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(b => b.StartTime)
                    .ToList();

                var confirmedBookings = allBookings
                    .Where(b => string.Equals(b.Status, "Confirmed", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(b => b.StartTime)
                    .ToList();

                var completedBookings = allBookings
                    .Where(b => string.Equals(b.Status, "Completed", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(b => b.StartTime)
                    .ToList();

                // Update UI on main thread
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    // Populate Pending (Upcoming) tab
                    UpcomingJobs.Clear();
                    foreach (var booking in pendingBookings)
                    {
                        var job = ConvertBookingToJob(booking);
                        UpcomingJobs.Add(job);
                    }

                    // Populate Confirmed (Active) tab
                    ActiveJobs.Clear();
                    foreach (var booking in confirmedBookings)
                    {
                        var job = ConvertBookingToJob(booking);
                        ActiveJobs.Add(job);
                    }

                    // Populate Completed tab
                    CompletedBookings.Clear();
                    CompletedJobs.Clear();
                    foreach (var booking in completedBookings)
                    {
                        CompletedBookings.Add(booking);
                        var job = ConvertBookingToJob(booking);
                        CompletedJobs.Add(job);
                    }
                });

                System.Diagnostics.Debug.WriteLine($"Pending: {UpcomingJobs.Count}, Confirmed: {ActiveJobs.Count}, Completed: {CompletedBookings.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading bookings by status: {ex.Message}");
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Shell.Current.DisplayAlert("Error", $"An error occurred while loading bookings: {ex.Message}", "OK");
                });
            }
            finally
            {
                IsBusy = false;
            }
        }

        private Job ConvertBookingToJob(Booking booking)
        {
            return booking.Job ?? new Job
            {
                JobId = booking.JobId,
                Title = booking.Service,
                Description = booking.SpecialRequirements,
                Address = "",
                ProposedAmount = 0,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                Status = booking.Status,
                ServiceType = booking.Service
            };
        }

        private void LoadActivities()
        {
            if (IsWorker)
            {
                LoadWorkerActivities();
            }
            else
            {
                LoadCustomerActivities();
            }
        }

        private void LoadWorkerActivities()
        {
            Activities.Add(new ActivityItem
            {
                Id = 1,
                Title = "Application Accepted",
                Description = "Your application for elderly care position was accepted",
                Time = DateTime.Now.AddHours(-2),
                Type = ActivityType.RequestAccepted,
                IsRead = false
            });

            Activities.Add(new ActivityItem
            {
                Id = 2,
                Title = "New Job Available",
                Description = "A new medical assistance job is available in Camps Bay area",
                Time = DateTime.Now.AddHours(-5),
                Type = ActivityType.NewCaregiver,
                IsRead = true
            });

            Activities.Add(new ActivityItem
            {
                Id = 3,
                Title = "Payment Received",
                Description = "Payment of R280 has been processed for last week's services",
                Time = DateTime.Now.AddDays(-1),
                Type = ActivityType.Payment,
                IsRead = true
            });
        }

        private void LoadCustomerActivities()
        {
            Activities.Add(new ActivityItem
            {
                Id = 1,
                Title = "Care Request Accepted",
                Description = "Naledi Molefe accepted your care request for elderly care",
                Time = DateTime.Now.AddHours(-2),
                Type = ActivityType.RequestAccepted,
                IsRead = false
            });

            Activities.Add(new ActivityItem
            {
                Id = 2,
                Title = "Service Completed",
                Description = "Zanele Khumalo completed a 4-hour care session",
                Time = DateTime.Now.AddHours(-5),
                Type = ActivityType.ServiceCompleted,
                IsRead = true
            });

            Activities.Add(new ActivityItem
            {
                Id = 3,
                Title = "Payment Processed",
                Description = "Payment of R350 has been processed successfully",
                Time = DateTime.Now.AddDays(-1),
                Type = ActivityType.Payment,
                IsRead = true
            });
        }

        public override void OnAppearing()
        {
            base.OnAppearing();
            
            // Load data asynchronously when page appears
            _ = Task.Run(async () =>
            {
                try
                {
                    await LoadBookingsByStatus();
                    
                    // Reload job applications for customers
                    if (IsCustomer && _jobApiService != null && _jobApplicationApiService != null)
                    {
                        await LoadJobApplicationsAsync();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error in OnAppearing: {ex.Message}");
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await Shell.Current.DisplayAlert("Error", $"Failed to load activity data: {ex.Message}", "OK");
                    });
                }
            });
        }

        private void ClearInactiveTabData()
        {
            // Cache and clear only the tabs that are not currently selected
            switch (SelectedTabIndex)
            {
                case 0: // Pending visible
                    if (ActiveJobs.Count > 0)
                    {
                        _activeCache = ActiveJobs.ToList();
                        ActiveJobs.Clear();
                    }
                    if (CompletedJobs.Count > 0)
                    {
                        _completedJobsCache = CompletedJobs.ToList();
                        CompletedJobs.Clear();
                    }
                    if (CompletedBookings.Count > 0)
                    {
                        _completedBookingsCache = CompletedBookings.ToList();
                        CompletedBookings.Clear();
                    }
                    if (JobApplications.Count > 0)
                    {
                        _applicationsCache = JobApplications.ToList();
                        JobApplications.Clear();
                    }
                    break;

                case 1: // Confirmed visible
                    if (UpcomingJobs.Count > 0)
                    {
                        _upcomingCache = UpcomingJobs.ToList();
                        UpcomingJobs.Clear();
                    }
                    if (CompletedJobs.Count > 0)
                    {
                        _completedJobsCache = CompletedJobs.ToList();
                        CompletedJobs.Clear();
                    }
                    if (CompletedBookings.Count > 0)
                    {
                        _completedBookingsCache = CompletedBookings.ToList();
                        CompletedBookings.Clear();
                    }
                    if (JobApplications.Count > 0)
                    {
                        _applicationsCache = JobApplications.ToList();
                        JobApplications.Clear();
                    }
                    break;

                case 2: // Completed visible
                    if (UpcomingJobs.Count > 0)
                    {
                        _upcomingCache = UpcomingJobs.ToList();
                        UpcomingJobs.Clear();
                    }
                    if (ActiveJobs.Count > 0)
                    {
                        _activeCache = ActiveJobs.ToList();
                        ActiveJobs.Clear();
                    }
                    // Keep completed collections; they are the visible data
                    break;
            }
        }

        private void RestoreActiveTabData(int activeIndex)
        {
            switch (activeIndex)
            {
                case 0: // Pending
                    if (UpcomingJobs.Count == 0 && _upcomingCache != null)
                    {
                        foreach (var job in _upcomingCache)
                            UpcomingJobs.Add(job);
                    }
                    if (JobApplications.Count == 0 && _applicationsCache != null)
                    {
                        foreach (var application in _applicationsCache)
                            JobApplications.Add(application);
                    }
                    break;
                case 1: // Confirmed
                    if (ActiveJobs.Count == 0 && _activeCache != null)
                    {
                        foreach (var job in _activeCache)
                            ActiveJobs.Add(job);
                    }
                    break;
                case 2: // Completed
                    if (CompletedJobs.Count == 0 && _completedJobsCache != null)
                    {
                        foreach (var job in _completedJobsCache)
                            CompletedJobs.Add(job);
                    }
                    if (CompletedBookings.Count == 0 && _completedBookingsCache != null)
                    {
                        foreach (var booking in _completedBookingsCache)
                            CompletedBookings.Add(booking);
                    }
                    break;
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

                // Get current customer profile
                var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                if (profile is not Customer customer)
                {
                    await Shell.Current.DisplayAlert("Error", "Customer profile not found.", "OK");
                    return;
                }

                if (application.Job == null || application.Worker == null)
                {
                    await Shell.Current.DisplayAlert("Error", "Job or Worker information missing.", "OK");
                    return;
                }

                // 1. Create booking with Confirmed status
                var createBookingDto = new WeCare.CoreLib.Models.DTOs.CreateBookingDTO
                {
                    JobId = application.JobId,
                    CustomerId = customer.CustomerId,
                    WorkerId = application.WorkerId,
                    BookingDate = DateTime.UtcNow,
                    StartTime = application.Job.StartTime,
                    EndTime = application.Job.EndTime,
                    Service = application.Job.ServiceType,
                    SpecialRequirements = application.Job.Description
                };

                var booking = await _bookingApiService.CreateBookingAsync(createBookingDto);
                
                if (booking == null)
                {
                    await Shell.Current.DisplayAlert("Error", "Failed to create booking.", "OK");
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"Booking created: BookingId={booking.BookingId}, Status={booking.Status}");

                // 2. Update booking status to Confirmed
                bool bookingUpdated = await _bookingApiService.UpdateBookingStatusAsync(booking.BookingId, "Confirmed");
                
                if (!bookingUpdated)
                {
                    System.Diagnostics.Debug.WriteLine("Warning: Booking status update failed");
                }

                // 3. Update job status to Assigned
                if (_jobApiService != null)
                {
                    bool jobUpdated = await _jobApiService.UpdateJobStatusAsync(application.JobId, "Assigned");
                    
                    if (jobUpdated)
                    {
                        System.Diagnostics.Debug.WriteLine($"Job {application.JobId} status updated to Assigned");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Warning: Job status update failed");
                    }
                }

                // 4. Delete the application
                if (_jobApplicationApiService != null)
                {
                    await _jobApplicationApiService.DeleteAsync(application.ApplicationId);
                    System.Diagnostics.Debug.WriteLine($"Application {application.ApplicationId} deleted");
                }

                // 5. Success message
                await Shell.Current.DisplayAlert("Success", 
                    $"Application from {workerName} has been accepted!\n\nThe job will now appear in your Confirmed tab.", 
                    "OK");

                // 6. Refresh data to show in Confirmed tab
                await LoadJobApplicationsAsync(); // Refresh applications list
                await LoadBookingsByStatus(); // Reload bookings to show in Confirmed tab

                System.Diagnostics.Debug.WriteLine("Accept application completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnAcceptApplicationAsync: {ex.Message}");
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

                if (_jobApplicationApiService != null)
                {
                    bool success = await _jobApplicationApiService.DeleteAsync(application.ApplicationId);

                    if (success)
                    {
                        await Shell.Current.DisplayAlert("Success", 
                            $"Application from {workerName} has been rejected.", 
                            "OK");

                        // Remove from collection
                        JobApplications.Remove(application);
                    }
                    else
                    {
                        await Shell.Current.DisplayAlert("Error", "Unable to reject application.", "OK");
                    }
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

        private async Task LoadJobApplicationsAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                JobApplications.Clear();

                var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                if (profile is not Customer customer || _jobApiService == null || _jobApplicationApiService == null)
                {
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
                            // Ensure Job property is populated
                            if (application.Job == null)
                            {
                                application.Job = job;
                            }

                            JobApplications.Add(application);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error loading applications for job {job.JobId}: {ex.Message}");
                    }
                }

                System.Diagnostics.Debug.WriteLine($"Total applications loaded: {JobApplications.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading job applications: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnViewApplicationDetailsAsync(JobApplication? application)
        {
            if (application == null) return;

            try
            {
                var workerName = application.Worker != null 
                    ? $"{application.Worker.FirstName} {application.Worker.LastName}" 
                    : "Worker";

                var details = new StringBuilder();
                details.AppendLine($"=== WORKER DETAILS ===");
                details.AppendLine($"Name: {workerName}");

                if (application.Worker != null)
                {
                    details.AppendLine($"Phone: {application.Worker.PhoneNumber}");
                    details.AppendLine($"Location: {application.Worker.Address}");
                    details.AppendLine($"Skills: {application.Worker.Skills}");
                    details.AppendLine($"Verified: {(application.Worker.IsVerified ? "Yes ?" : "No")}");
                    details.AppendLine();
                    details.AppendLine($"Bio: {application.Worker.Bio}");
                }

                details.AppendLine();
                details.AppendLine($"=== JOB DETAILS ===");
                
                if (application.Job != null)
                {
                    details.AppendLine($"Title: {application.Job.Title}");
                    details.AppendLine($"Description: {application.Job.Description}");
                    details.AppendLine($"Start: {application.Job.StartTime:MMM dd, yyyy HH:mm}");
                    details.AppendLine($"End: {application.Job.EndTime:MMM dd, yyyy HH:mm}");
                    details.AppendLine($"Location: {application.Job.Address}");
                    details.AppendLine($"Service Type: {application.Job.ServiceType}");
                }

                details.AppendLine();
                details.AppendLine($"=== APPLICATION DETAILS ===");
                details.AppendLine($"Proposed Rate: R{application.ProposedRate:F2}/hour");
                details.AppendLine();
                details.AppendLine($"Proposal Message:");
                details.AppendLine(application.ProposalMessage);

                await Shell.Current.DisplayAlert("Application Details", details.ToString(), "Close");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Unable to view details: {ex.Message}", "OK");
            }
        }
    }

    public class ActivityItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Time { get; set; }
        public ActivityType Type { get; set; }
        public bool IsRead { get; set; }
    }

    public enum ActivityType { RequestAccepted, ServiceCompleted, NewMessage, Payment, NewCaregiver }
}