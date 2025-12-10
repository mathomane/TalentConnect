using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using WeCare.CoreLib.Models;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.ViewModels
{
    public class WorkerSelectionViewModel : BaseViewModel
    {
        private readonly IWorkerService _workerService;
        private IDataCacheService _dataCacheService;

        public WorkerSelectionViewModel(IWorkerService workerService, IDataCacheService dataCacheService)
        {
            IsBusy = false;
            Title = "Worker";
            SelectWorkerCommand = new AsyncRelayCommand<Worker>(OnSelectWorker);

            _workerService = workerService;
            _dataCacheService = dataCacheService;
        }

        public ICommand SelectWorkerCommand { get; }

        private ObservableCollection<Worker> _workers = new ObservableCollection<Worker>();
        public ObservableCollection<Worker> Workers
        {
            get => _workers;
            set => SetProperty(ref _workers, value);
        }

        private Worker? _selectedWorker;
        public Worker? SelectedWorker
        {
            get => _selectedWorker;
            set => SetProperty(ref _selectedWorker, value);
        }

        public async Task RefreshWorkersAsync()
        {
            if (IsBusy)
            {
                Debug.WriteLine("RefreshWorkerAsync: Already busy, returning");
                return;
            }

            Debug.WriteLine("RefreshWorkerAsync: Starting...");
            IsBusy = true;
            try
            {
                var workers = await _workerService.GetAllWorkersAsync();

                Debug.WriteLine($"RefreshWorkerAsync: Retrieved {workers.Count} workers");

                // If no workers from API, add test workers for debugging
                if (workers.Count == 0)
                {
                    Debug.WriteLine("No workers from API, adding South African test workers");
                    workers = new List<Worker>
                    {
                        new Worker
                        {
                            WorkerId = 1,
                            FirstName = "Thabo",
                            LastName = "Maseko",
                            PhoneNumber = "+27 81 234 5678",
                            Address = "Johannesburg, Gauteng",
                            Skills = "Plumbing, Geyser Installation",
                            Bio = "Ervare loodgieter met 10 jaar ondervinding.",
                            IsVerified = true
                        },
                        new Worker
                        {
                            WorkerId = 2,
                            FirstName = "Naledi",
                            LastName = "Molefe",
                            PhoneNumber = "+27 82 345 6789",
                            Address = "Cape Town, Western Cape",
                            Skills = "Electrical Work, Solar Systems",
                            Bio = "Licensed electrician specializing in home electrical systems.",
                            IsVerified = true
                        },
                        new Worker
                        {
                            WorkerId = 3,
                            FirstName = "Zanele",
                            LastName = "Khumalo",
                            PhoneNumber = "+27 86 789 0123",
                            Address = "Port Elizabeth, Eastern Cape",
                            Skills = "Deep Cleaning, Domestic Cleaning",
                            Bio = "Professional home cleaner with eco-friendly solutions.",
                            IsVerified = true
                        },
                        new Worker
                        {
                            WorkerId = 4,
                            FirstName = "Sipho",
                            LastName = "Ngcobo",
                            PhoneNumber = "+27 83 456 7890",
                            Address = "Durban, KwaZulu-Natal",
                            Skills = "Carpentry, Built-in Cupboards",
                            Bio = "Master carpenter with 15 years experience.",
                            IsVerified = true
                        }
                    };
                }

                Workers = new ObservableCollection<Worker>(workers);
                Debug.WriteLine($"RefreshWorkerAsync: Set Worker collection with {Workers.Count} items");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error refreshing workers: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                await Shell.Current.DisplayAlert("Error", "Unable to load workers. Please try again.", "OK");
            }
            finally
            {
                IsBusy = false;
                Debug.WriteLine("RefreshWorkerAsync: Completed");
            }
        }

        public async void RefreshWorkers()
        {
            await RefreshWorkersAsync();
        }

        private async Task OnSelectWorker(Worker? worker)
        {
            if (IsBusy || worker == null) return;

            IsBusy = true;
            try
            {
                // Set selected worker
                SelectedWorker = worker;

                // Fetch complete worker data from API and cache it
                Debug.WriteLine($"Fetching complete data for worker ID: {worker.WorkerId}");
                var completeWorkerData = await _workerService.GetWorkerByIdAsync(worker.WorkerId);

                if (completeWorkerData != null)
                {
                    // Create a user entity for the worker
                    var user = new User
                    {
                        UserId = completeWorkerData.UserId,
                        Email = $"{completeWorkerData.FirstName.ToLower()}.{completeWorkerData.LastName.ToLower()}@wecare.com",
                        Role = WeCare.CoreLib.Models.UserRole.Worker,
                        IsVerified = completeWorkerData.IsVerified,
                        CreatedAt = DateTime.Now
                    };

                    // Cache both user and worker data using the profile method
                    _dataCacheService.CacheUserProfile(user, worker: completeWorkerData);
                    Debug.WriteLine($"Cached complete worker profile: {completeWorkerData.FirstName} {completeWorkerData.LastName}");
                }
                else
                {
                    // Fallback: create user entity for selected worker
                    var user = new User
                    {
                        UserId = worker.UserId,
                        Email = $"{worker.FirstName.ToLower()}.{worker.LastName.ToLower()}@wecare.com",
                        Role = WeCare.CoreLib.Models.UserRole.Worker,
                        IsVerified = worker.IsVerified,
                        CreatedAt = DateTime.Now
                    };

                    _dataCacheService.CacheUserProfile(user, worker: worker);
                    Debug.WriteLine($"Cached selected worker profile (fallback): {worker.FirstName} {worker.LastName}");
                }

                // Update the AppShell tab visibility
                if (Shell.Current is AppShell appShell)
                {
                    appShell.UpdateTabVisibility();
                }

                // Navigate to main tabs with Home as default
                await Shell.Current.GoToAsync("//Home");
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

        private RelayCommand? loadWorkersCommand;
        public ICommand LoadWorkersCommand => loadWorkersCommand ??= new RelayCommand(LoadWorkers);

        private void LoadWorkers()
        {
            RefreshWorkers();
        }

        public override void OnAppearing()
        {
            Debug.WriteLine("WorkerSelectionViewModel OnAppearing called");
            base.OnAppearing();

            IsBusy = false;
            SelectedWorker = null;

            Debug.WriteLine("Starting to refresh workers...");
            RefreshWorkers();
        }

    }
}
