using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using WeCareMauiApp.Intefaces;
using WeCare.CoreLib.Models;

namespace WeCareMauiApp.Services
{
    public class DataCacheService : IDataCacheService
    {
    // Use an in-memory cache for fast access during the app's lifetime.
     // Libraries like `Microsoft.Extensions.Caching.Memory` can be used for more advanced features.

    //This class is responsible for caching the logged-in user's data

        private readonly IMemoryCache _memoryCache;
        
        // Cache keys for different data types
        private const string USER_CACHE_KEY = "cached_user";
     private const string CUSTOMER_CACHE_KEY = "cached_customer";
   private const string WORKER_CACHE_KEY = "cached_worker";
        
        // Cache expiration time (24 hours by default)
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromHours(24);

        public DataCacheService(IMemoryCache memoryCache)
        {
    _memoryCache = memoryCache;
        }

        #region User Caching Methods

        public void CacheUser(User user)
        {
            if (user == null) return;
            
     var cacheEntryOptions = new MemoryCacheEntryOptions
     {
     AbsoluteExpirationRelativeToNow = _cacheExpiration,
                Priority = CacheItemPriority.High
  };
            
_memoryCache.Set(USER_CACHE_KEY, user, cacheEntryOptions);
        }

 public User? GetCachedUser()
   {
            return _memoryCache.TryGetValue(USER_CACHE_KEY, out User? user) ? user : null;
        }

        public void ClearUser()
  {
            _memoryCache.Remove(USER_CACHE_KEY);
        }

        #endregion

     #region Customer Caching Methods

        public void CacheCustomer(Customer customer)
        {
 if (customer == null) return;
            
 var cacheEntryOptions = new MemoryCacheEntryOptions
  {
      AbsoluteExpirationRelativeToNow = _cacheExpiration,
              Priority = CacheItemPriority.High
         };
            
  _memoryCache.Set(CUSTOMER_CACHE_KEY, customer, cacheEntryOptions);
        }

        public Customer? GetCachedCustomer()
        {
      return _memoryCache.TryGetValue(CUSTOMER_CACHE_KEY, out Customer? customer) ? customer : null;
  }

        public void ClearCustomer()
        {
     _memoryCache.Remove(CUSTOMER_CACHE_KEY);
        }

     #endregion

        #region Worker Caching Methods

        public void CacheWorker(Worker worker)
        {
    if (worker == null) return;
            
    var cacheEntryOptions = new MemoryCacheEntryOptions
         {
         AbsoluteExpirationRelativeToNow = _cacheExpiration,
 Priority = CacheItemPriority.High
            };
            
    _memoryCache.Set(WORKER_CACHE_KEY, worker, cacheEntryOptions);
   }

 public Worker? GetCachedWorker()
        {
            return _memoryCache.TryGetValue(WORKER_CACHE_KEY, out Worker? worker) ? worker : null;
        }

        public void ClearWorker()
     {
            _memoryCache.Remove(WORKER_CACHE_KEY);
        }

        #endregion

        #region Combined Profile Methods

        public void CacheUserProfile(User user, Customer? customer = null, Worker? worker = null)
        {
     if (user == null) return;

            // Cache the user
            CacheUser(user);

            // Cache customer or worker based on user role
            switch (user.Role)
            {
      case UserRole.Customer:
  if (customer != null)
             CacheCustomer(customer);
         break;
                case UserRole.Worker:
     if (worker != null)
    CacheWorker(worker);
     break;
            }
        }

        public (User? user, Customer? customer, Worker? worker) GetCachedUserProfile()
        {
            var user = GetCachedUser();
     var customer = GetCachedCustomer();
            var worker = GetCachedWorker();

            return (user, customer, worker);
        }

        /// <summary>
        /// Gets the current user's profile information based on their role
        /// </summary>
        /// <returns>A tuple containing the user and their role-specific profile (customer or worker)</returns>
        public (User? user, object? profile) GetCurrentUserProfile()
        {
var user = GetCachedUser();
         if (user == null) return (null, null);

    switch (user.Role)
          {
  case WeCare.CoreLib.Models.UserRole.Customer:
     return (user, GetCachedCustomer());
    case WeCare.CoreLib.Models.UserRole.Worker:
         return (user, GetCachedWorker());
  default:
      return (user, null);
  }
  }

   /// <summary>
        /// Gets the display name for the current user
 /// </summary>
 /// <returns>The user's display name or null if no user is cached</returns>
      public string? GetCurrentUserDisplayName()
        {
            var (user, profile) = GetCurrentUserProfile();
            
    if (profile is Customer customer)
        {
           return $"{customer.FirstName} {customer.LastName}";
       }
 else if (profile is Worker worker)
 {
        return $"{worker.FirstName} {worker.LastName}";
   }
    
return user?.Email; // Fallback to email if profile not available
        }

        #endregion

      #region Utility Methods

        public void ClearAllCache()
 {
  ClearUser();
    ClearCustomer();
            ClearWorker();
        }

public bool IsUserCached()
    {
   return _memoryCache.TryGetValue(USER_CACHE_KEY, out _);
        }

        public bool IsCustomerCached()
        {
            return _memoryCache.TryGetValue(CUSTOMER_CACHE_KEY, out _);
        }

     public bool IsWorkerCached()
        {
     return _memoryCache.TryGetValue(WORKER_CACHE_KEY, out _);
     }

        public UserRole? GetCurrentUserRole()
        {
       var user = GetCachedUser();
      return user?.Role;
        }

        /// <summary>
   /// Ensures there is some cached data available for testing purposes
        /// </summary>
  public void EnsureTestDataExists()
        {
  var userRole = GetCurrentUserRole();
var (user, profile) = GetCurrentUserProfile();

    if (user == null || profile == null)
{
         // Create test user data if none exists
    var testUser = new User
                {
          UserId = 1,
 Email = "testuser@wecare.com",
         Role = WeCare.CoreLib.Models.UserRole.Customer,
   IsVerified = true,
            CreatedAt = DateTime.Now
                };
     
          var testCustomer = new Customer
        {
          CustomerId = 1,
       UserId = 1,
     FirstName = "Test",
          LastName = "User",
             PhoneNumber = "+27 82 123 4567",
      Address = "123 Test Street, Cape Town",
             CreatedAt = DateTime.Now
      };
           
                CacheUserProfile(testUser, customer: testCustomer);
 System.Diagnostics.Debug.WriteLine("Created test user data for demo purposes");
    }
        }

        #endregion
    }
}
