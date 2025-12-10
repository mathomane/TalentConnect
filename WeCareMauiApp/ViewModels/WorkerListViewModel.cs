using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareMauiApp.Services;
using WeCareMauiApp.Intefaces;
using System.Transactions;

namespace WeCareMauiApp.ViewModels
{
    public class WorkerListViewModel : BaseViewModel
 {
        private double selectedDistance = 5.0; // Default to 5km
  private readonly LocationApiService _locationApiService;
  private readonly IWorkerService _workerApiService;
        private readonly IDataCacheService _dataCacheService;
        private LocationRequest? _customerLocation;
   private int _currentUserId;
        private List<double> _distance;

        public double SelectedDistance
   {
       get => selectedDistance;
      set => SetProperty(ref selectedDistance, value);
        }

        public WorkerListViewModel(LocationApiService locationApiService, IWorkerService workerApiService, IDataCacheService dataCacheService)
        {
            _locationApiService = locationApiService;
            _workerApiService = workerApiService;
            _dataCacheService = dataCacheService;

            // Initialize _currentUserId after _dataCacheService is assigned
            var cachedCustomer = _dataCacheService.GetCachedCustomer();
            _currentUserId = cachedCustomer != null ? cachedCustomer.UserId : 0; // Fallback to 0 if not found

            Title = "Workers";
            Workers = new ObservableCollection<Worker>();
            NearbyLocations = new ObservableCollection<LocationResult>();

            LoadWorkersCommand = new AsyncRelayCommand(OnLoadWorkers);
            WorkerSelectedCommand = new AsyncRelayCommand<Worker>(OnWorkerSelected);
            NavigateToHomeCommand = new AsyncRelayCommand(OnNavigateToHome);
            ConfirmDistanceCommand = new AsyncRelayCommand(OnConfirmDistance);

            // Get customer location and load data when initialized
            _ = Task.Run(async () => await InitializeAsync());
        }

        public ObservableCollection<Worker> Workers { get; }
        public ObservableCollection<LocationResult> NearbyLocations { get; }

        public List<double> Distance { get; }
    public IAsyncRelayCommand LoadWorkersCommand { get; }
        public IAsyncRelayCommand<Worker> WorkerSelectedCommand { get; }
   public IAsyncRelayCommand NavigateToHomeCommand { get; }
      public IAsyncRelayCommand ConfirmDistanceCommand { get; }

        private async Task InitializeAsync()
        {
      await GetCustomerLocationAsync();
     await OnLoadWorkers();
        }

        private async Task GetCustomerLocationAsync()
{
            try
            {
                // Get the customer's location from the database using their UserId
                _customerLocation = await _locationApiService.GetUserLocationAsync(_currentUserId);


            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting customer location: {ex.Message}");
            }

   }

        private async Task OnConfirmDistance()
 {
            await OnLoadWorkers(); // Reload workers with new distance
    }

   private async Task OnNavigateToHome()
        {
     try
         {
  await Shell.Current.GoToAsync("///Home");
     }
       catch (Exception ex)
         {
       await Shell.Current.DisplayAlert("Error", $"Unable to navigate to home: {ex.Message}", "OK");
      }
  }

        private async Task OnLoadWorkers()
{
       if (IsBusy) return;

  IsBusy = true;
    try
    {
    Workers.Clear();
        NearbyLocations.Clear();

      if (_customerLocation != null)
        {
       // Get nearby locations from the API using customer's location from database
 var nearbyLocations = await _locationApiService.GetLocationsWithinRadiusAsync(
  _customerLocation.Latitude,
     _customerLocation.Longitude,
       (decimal)SelectedDistance);

             Debug.WriteLine($"Found {nearbyLocations.Count} nearby locations");

 // Add to observable collection
       foreach (var location in nearbyLocations)
        {
   NearbyLocations.Add(location);

  }

        // Convert LocationResult to Worker objects for display
       foreach (var locationResult in nearbyLocations)
       {
     var worker = new Worker
   {
    WorkerId = locationResult.LocationID,
    FirstName = locationResult.FirstName,
 LastName = locationResult.LastName,
         Bio = locationResult.Bio,
 Skills = locationResult.Skills,
   IsVerified = locationResult.IsVerified,
       Address = locationResult.LocationName,
       PhoneNumber = "+27 XX XXX XXXX", // Default as API doesn't provide phone
 CreatedAt = DateTime.Now

         };

          // Add distance information to the worker's bio
      worker.Bio += $"\n Distance: {locationResult.DistanceInKm:F1} km away";

         Workers.Add(worker);
 }
  }

  Debug.WriteLine($"Loaded {Workers.Count} workers");
  }
     catch (Exception ex)
  {
       Debug.WriteLine($"Error in OnLoadWorkers: {ex.Message}");
      await Shell.Current.DisplayAlert("Error", $"Unable to load workers: {ex.Message}", "OK");
      
      }
   finally
            {
    IsBusy = false;
        }
 }

        private async Task OnWorkerSelected(Worker? worker)
   {
       if (worker == null || IsBusy) return;

  IsBusy = true;
            try
    {
     await Shell.Current.GoToAsync($"WorkerDetail?workerId={worker.WorkerId}");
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

        private List<Worker> GetSampleWorkers()
     {
       return new List<Worker>
 {
     new Worker
   {
        WorkerId = 1,
 FirstName = "Thabo",
 LastName = "Maseko",
       PhoneNumber = "+27 81 234 5678",
         Bio = "Ervare loodgieter met 10 jaar ondervinding in residensiële en kommersiële loodgieterswerk.",
    Address = "Johannesburg, Gauteng",
     Skills = "Plumbing, Pipe Repair, Geyser Installation",
          IsVerified = true,
     CreatedAt = DateTime.Now.AddDays(-60)
 },
   new Worker
       {
     WorkerId = 2,
       FirstName = "Naledi",
         LastName = "Molefe",
    PhoneNumber = "+27 82 345 6789",
     Bio = "Professional electrician specializing in home electrical systems and solar installations.",
         Address = "Cape Town, Western Cape",
     Skills = "Electrical Work, Wiring, Solar Systems, Compliance Certificates",
      IsVerified = true,
   CreatedAt = DateTime.Now.AddDays(-45)
     },
     new Worker
      {
       WorkerId = 3,
   FirstName = "Sipho",
   LastName = "Ngcobo",
 PhoneNumber = "+27 83 456 7890",
      Bio = "Master carpenter with 15 years experience in custom woodwork, built-in cupboards, and home renovations.",
    Address = "Durban, KwaZulu-Natal",
         Skills = "Carpentry, Woodworking, Built-in Cupboards, Deck Building",
   IsVerified = true,
       CreatedAt = DateTime.Now.AddDays(-30)
  }
};
        }
    }
}