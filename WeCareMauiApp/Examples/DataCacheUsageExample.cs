using WeCare.CoreLib.Models;
using WeCareMauiApp.Intefaces;
using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Examples
{
    /// <summary>
    /// Example demonstrating how to use the DataCacheService with the new enhanced features
    /// This file is for reference only and shows common usage patterns
    /// </summary>
    public class DataCacheUsageExample
    {
   private readonly IDataCacheService _dataCacheService;

   public DataCacheUsageExample(IDataCacheService dataCacheService)
  {
         _dataCacheService = dataCacheService;
        }

   /// <summary>
   /// Example: Caching user data after successful selection and API call
  /// </summary>
   public async Task CacheSelectedUserExample(int customerId)
        {
       // This is how the CustomerSelectionViewModel now works:
   
   // 1. User selects a customer from the list
   var selectedCustomer = new Customer { CustomerId = customerId };
    
   // 2. Fetch complete customer data from API (now implemented)
            // var completeCustomerData = await _customerService.GetCustomerByIdAsync(customerId);
  
      // 3. Cache the complete customer data
      // _dataCacheService.CacheCustomer(completeCustomerData);
            
 // The same pattern applies to workers
        }

        /// <summary>
        /// Example: Retrieving cached user data with enhanced methods
        /// </summary>
      public void RetrieveCachedDataExample()
    {
        // Check if user is cached
   if (_dataCacheService.IsUserCached())
   {
 var user = _dataCacheService.GetCachedUser();
      var userRole = _dataCacheService.GetCurrentUserRole();
     
     Console.WriteLine($"Cached user: {user?.Email}, Role: {userRole}");
      }

            // Get current user profile (enhanced method)
        var (currentUser, currentProfile) = _dataCacheService.GetCurrentUserProfile();
            
      if (currentUser != null)
            {
 switch (currentUser.Role)
      {
 case WeCare.CoreLib.Models.UserRole.Customer when currentProfile is Customer customer:
          Console.WriteLine($"Customer: {customer.FirstName} {customer.LastName}");
      Console.WriteLine($"Address: {customer.Address}");
        Console.WriteLine($"Phone: {customer.PhoneNumber}");
          break;
      case WeCare.CoreLib.Models.UserRole.Worker when currentProfile is Worker worker:
      Console.WriteLine($"Worker: {worker.FirstName} {worker.LastName}");
     Console.WriteLine($"Skills: {worker.Skills}");
    Console.WriteLine($"Bio: {worker.Bio}");
          break;
    }
    }

       // Get display name (enhanced method)
    var displayName = _dataCacheService.GetCurrentUserDisplayName();
   Console.WriteLine($"Display Name: {displayName}");
      }

    /// <summary>
        /// Example: Using cached data in ViewModels
      /// </summary>
        public class ExampleProfileViewModel : BaseViewModel
    {
         private readonly IDataCacheService _dataCacheService;

     public ExampleProfileViewModel(IDataCacheService dataCacheService)
         {
        _dataCacheService = dataCacheService;
      }

     private string _profileName = string.Empty;
     public string ProfileName
            {
     get => _profileName;
    set => SetProperty(ref _profileName, value);
       }

   private string _profileDetails = string.Empty;
            public string ProfileDetails
 {
  get => _profileDetails;
       set => SetProperty(ref _profileDetails, value);
       }

 public override void OnAppearing()
   {
     base.OnAppearing();
       LoadProfileData();
            }

          private void LoadProfileData()
      {
 // Use the enhanced cache methods
  ProfileName = _dataCacheService.GetCurrentUserDisplayName() ?? "Unknown User";
         
   var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                
   if (profile is Customer customer)
    {
    ProfileDetails = $"Address: {customer.Address}\nPhone: {customer.PhoneNumber}";
         }
          else if (profile is Worker worker)
    {
  ProfileDetails = $"Skills: {worker.Skills}\nVerified: {(worker.IsVerified ? "Yes" : "No")}";

        }
 }

      public async Task RefreshProfileData()
          {
        // Example: Refresh data from API and update cache
           var (user, profile) = _dataCacheService.GetCurrentUserProfile();
       
        if (user == null) return;

      IsBusy = true;
      try
        {
  if (user.Role == WeCare.CoreLib.Models.UserRole.Customer && profile is Customer customer)
      {
    // Fetch updated customer data from API
   // var updatedCustomer = await _customerService.GetCustomerByIdAsync(customer.CustomerId);
     // _dataCacheService.CacheCustomer(updatedCustomer);
        }
 else if (user.Role == WeCare.CoreLib.Models.UserRole.Worker && profile is Worker worker)
     {
          // Fetch updated worker data from API
   // var updatedWorker = await _workerService.GetWorkerByIdAsync(worker.WorkerId);
   // _dataCacheService.CacheWorker(updatedWorker);
    }

        // Refresh the UI
       LoadProfileData();
    }
 finally
      {
     IsBusy = false;
     }
         }
   }

    /// <summary>
     /// Example: Clearing cache on logout
        /// </summary>
  public void LogoutExample()
   {
       // Clear all cached data when user logs out
    _dataCacheService.ClearAllCache();
        }
    }
}