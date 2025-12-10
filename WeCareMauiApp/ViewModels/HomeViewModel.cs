using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Input;
using WeCare.CoreLib.Models;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.ViewModels
{
    public class HomeViewModel : BaseViewModel
 {
        private readonly IDataCacheService _dataCacheService;
 private string _userRole;
   private string _welcomeMessage;
        private string _userFirstName;
        private ImageSource _profileImageSource;

        public HomeViewModel(IDataCacheService dataCacheService)
        {
         _dataCacheService = dataCacheService;
            Title = "Home";

  FeaturedServices = new ObservableCollection<string>();
        RecentActivities = new ObservableCollection<string>();
         NearbyWorkers = new ObservableCollection<Worker>();
          AvailableJobs = new ObservableCollection<Job>();

            SearchCommand = new AsyncRelayCommand<string>(OnSearch);
       ServiceSelectedCommand = new AsyncRelayCommand<string>(OnServiceSelected);
  ViewAllWorkersCommand = new AsyncRelayCommand(OnViewAllWorkers);
            ViewAllActivitiesCommand = new AsyncRelayCommand(OnViewAllActivities);
  ViewJobsCommand = new AsyncRelayCommand(OnViewJobs);

  LoadCachedUserData();
            LoadHomeData();
            UpdateWelcomeMessage();
        }

        public string UserRole
  {
            get => _userRole;
        set => SetProperty(ref _userRole, value);
        }

        public string WelcomeMessage
        {
            get => _welcomeMessage;
            set => SetProperty(ref _welcomeMessage, value);
        }

   public string UserFirstName
{
         get => _userFirstName;
            set => SetProperty(ref _userFirstName, value);
  }

        public ImageSource ProfileImageSource
        {
            get => _profileImageSource;
            set => SetProperty(ref _profileImageSource, value);
        }

        public bool IsCustomer => UserRole == "Customer";
        public bool IsWorker => UserRole == "Worker";

        public ObservableCollection<string> FeaturedServices { get; }
        
     //   }
    public ObservableCollection<string> RecentActivities { get; }
        public ObservableCollection<Worker> NearbyWorkers { get; }
        public ObservableCollection<Job> AvailableJobs { get; }

        public ICommand SearchCommand { get; }
        public ICommand ServiceSelectedCommand { get; }
        public ICommand ViewAllWorkersCommand { get; }
        public ICommand ViewAllActivitiesCommand { get; }
        public ICommand ViewJobsCommand { get; }

        private void LoadCachedUserData()
        {
       // Ensure test data exists if no user is cached
    _dataCacheService.EnsureTestDataExists();
   
         // Get user role and name from cached data
var userRole = _dataCacheService.GetCurrentUserRole();
   var displayName = _dataCacheService.GetCurrentUserDisplayName();
         var (user, profile) = _dataCacheService.GetCurrentUserProfile();
    
      System.Diagnostics.Debug.WriteLine($"LoadCachedUserData - UserRole: {userRole}, DisplayName: {displayName}, User: {user?.Email}, Profile: {profile?.GetType().Name}");

   if (userRole.HasValue)
 {
        UserRole = userRole.Value.ToString();
}
else
  {
  // Fallback to preferences if no cached data
     UserRole = Preferences.Get("UserRole", "Customer");
 System.Diagnostics.Debug.WriteLine($"Using fallback UserRole: {UserRole}");
  }

        // Extract first name and profile image from cached profile data
    if (profile is Customer customer)
 {
 UserFirstName = customer.FirstName;
 System.Diagnostics.Debug.WriteLine($"Set UserFirstName from Customer: {UserFirstName}");
            LoadProfileImage(customer.ImageData);
        }
else if (profile is Worker worker)
       {
     UserFirstName = worker.FirstName;
 System.Diagnostics.Debug.WriteLine($"Set UserFirstName from Worker: {UserFirstName}");
            LoadProfileImage(worker.ImageData);
}
      else
    {
  // Fallback to email or default name
    UserFirstName = user?.Email?.Split('@').FirstOrDefault()?.Split('.').FirstOrDefault() ?? "User";
        System.Diagnostics.Debug.WriteLine($"Using fallback UserFirstName: {UserFirstName}");
            LoadProfileImage(null);
      }
   }

        private void LoadProfileImage(byte[]? imageData)
        {
            if (imageData != null && imageData.Length > 0)
            {
                try
                {
                    var stream = new MemoryStream(imageData);
                    ProfileImageSource = ImageSource.FromStream(() => stream);
                    System.Diagnostics.Debug.WriteLine("Loaded profile image from cached data for HomePage");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading profile image: {ex.Message}");
                    ProfileImageSource = ImageSource.FromFile("person.svg");
                }
            }
            else
            {
                // Default profile image
                ProfileImageSource = ImageSource.FromFile("person.svg");
                System.Diagnostics.Debug.WriteLine("Using default profile image for HomePage");
            }
        }

        private void UpdateWelcomeMessage()
        {
            var greeting = GetTimeBasedGreeting();
            var welcomeText = !string.IsNullOrEmpty(UserFirstName) ? $"{greeting}, {UserFirstName}!" : $"{greeting}!";

            WelcomeMessage = IsCustomer ?
                "Find the perfect caregiver for your needs" :
                "Discover care opportunities near you";

    // Update the welcome text property for binding
      Title = welcomeText;
        }

        private string GetTimeBasedGreeting()
        {
            var hour = DateTime.Now.Hour;
            return hour switch
  {
   >= 5 and < 12 => "Good morning",
       >= 12 and < 17 => "Good afternoon",
             >= 17 and < 21 => "Good evening",
       _ => "Good night"
            };
        }

        private void LoadHomeData()
{
            // Featured Services (for customers)
          if (IsCustomer)
       {
          FeaturedServices.Add("Personal Care");
  FeaturedServices.Add("Medical Assistance");
     FeaturedServices.Add("Companionship");
          FeaturedServices.Add("Household Help");


          // Load nearby workers for customers
          LoadNearbyWorkers();
      }
     else
 {
  // For workers, show job categories they can apply for
     FeaturedServices.Add("Personal Care Jobs");
        FeaturedServices.Add("Medical Care Jobs");
      FeaturedServices.Add("Companion Jobs");
   FeaturedServices.Add("Household Jobs");

                // Load available jobs for workers
   LoadAvailableJobs();
            }

            // Recent Activities
            LoadRecentActivities();
        }

        private void LoadNearbyWorkers()
      {
            // South African localized nearby workers data
   NearbyWorkers.Add(new Worker
            {
WorkerId = 1,
                FirstName = "Thabo",
       LastName = "Maseko",
                Address = "2.1 km away – Johannesburg, Gauteng",
        Skills = "Plumbing, Geyser Installation",
     IsVerified = true,
                Bio = "Ervare loodgieter met 10 jaar ondervinding in geyser herstelwerk en loodgieterswerk."
            });

            NearbyWorkers.Add(new Worker
        {
          WorkerId = 2,
     FirstName = "Naledi",
        LastName = "Molefe",
           Address = "3.5 km away – Cape Town, Western Cape",
    Skills = "Electrical Work, Solar Systems",
         IsVerified = true,
        Bio = "Licensed electrician specializing in home electrical systems and solar installations."
            });

            NearbyWorkers.Add(new Worker
{
       WorkerId = 3,
         FirstName = "Zanele",
            LastName = "Khumalo",
  Address = "1.8 km away – Port Elizabeth, Eastern Cape",
    Skills = "Deep Cleaning, Domestic Cleaning",
                IsVerified = true,
 Bio = "Professional home cleaner with eco-friendly cleaning solutions expertise."
       });

            NearbyWorkers.Add(new Worker
            {
        WorkerId = 4,
   FirstName = "Sipho",
     LastName = "Ngcobo",
 Address = "4.2 km away – Durban, KwaZulu-Natal",
     Skills = "Carpentry, Built-in Cupboards",
            IsVerified = true,
           Bio = "Master carpenter with 15 years experience in custom woodwork and renovations."
      });
        }

        private void LoadAvailableJobs()
     {
       // South African localized job data
     AvailableJobs.Add(new Job
          {
           JobId = 1,
      Title = "Geyser Repair Needed",
       Description = "Electric geyser not heating water properly. Need urgent repair before winter.",
       Address = "Sandton, Gauteng",
  ProposedAmount = 1500.00m,
            StartTime = DateTime.Now.AddDays(1),
         Status = "Open",
         ServiceType = "Plumbing"
            });

      AvailableJobs.Add(new Job
            {
    JobId = 2,
        Title = "Deep House Cleaning",
        Description = "Spring cleaning of entire 3-bedroom house including windows and carpets.",
        Address = "Claremont, Cape Town",
 ProposedAmount = 1800.00m,
 StartTime = DateTime.Now.AddDays(2),
                Status = "Open",
      ServiceType = "Cleaning"
 });

      AvailableJobs.Add(new Job
        {
          JobId = 3,
              Title = "Install Ceiling Fan",
  Description = "Need to install ceiling fan in main bedroom. Fan purchased from Builders Warehouse.",
    Address = "Durban North, KwaZulu-Natal",
    ProposedAmount = 600.00m,
        StartTime = DateTime.Now.AddDays(3),
        Status = "Open",
          ServiceType = "Electrical"
            });

            AvailableJobs.Add(new Job
            {
   JobId = 4,
            Title = "Garden Maintenance",
         Description = "Regular lawn mowing and indigenous garden maintenance needed.",
      Address = "Pretoria East, Gauteng",
    ProposedAmount = 800.00m,
        StartTime = DateTime.Now.AddDays(4),
 Status = "Open",
ServiceType = "Landscaping"
        });
        }

        private void LoadRecentActivities()
        {
      if (IsCustomer)
   {
    RecentActivities.Add("Your booking with Sarah Wilson was confirmed");
        RecentActivities.Add("New caregiver available in your area");
      RecentActivities.Add("Payment processed for last week's services");
            }
   else
            {
                RecentActivities.Add("New job posted in your area");
      RecentActivities.Add("Application accepted for elderly care position");
  RecentActivities.Add("Weekly earnings: $450 completed");
            }
      }

        private async Task OnSearch(string? query)
        {
    if (string.IsNullOrWhiteSpace(query)) return;

   if (IsCustomer)
   {
     await Shell.Current.DisplayAlert("Search", $"Searching for caregivers: {query}", "OK");
        // TODO: Navigate to worker search results
    }
     else
         {
             await Shell.Current.DisplayAlert("Search", $"Searching for jobs: {query}", "OK");
  // TODO: Navigate to job search results
     }
        }

        private async Task OnServiceSelected(string? service)
  {
            if (string.IsNullOrWhiteSpace(service)) return;

       await Shell.Current.DisplayAlert("Service", $"Selected: {service}", "OK");
  // TODO: Navigate to service category
        }

        private async Task OnViewAllWorkers()
      {
  if (IsCustomer)
         {
            await Shell.Current.GoToAsync("WorkerList");
       }
        }

        private async Task OnViewJobs()
        {
      if (IsWorker)
            {
     await Shell.Current.GoToAsync("//MainTabs/Activity");
         }
        }

        private async Task OnViewAllActivities()
  {
            await Shell.Current.GoToAsync("//MainTabs/Activity");
        }

   public override void OnAppearing()
        {
         base.OnAppearing();
     // Refresh cached data when page appears
  LoadCachedUserData();
          UpdateWelcomeMessage();
        }
  }
}