using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeCare.CoreLib.Models;

namespace WeCareMauiApp.Intefaces
{
    public interface IDataCacheService
    {
        // User caching methods
        void CacheUser(User user);
        User? GetCachedUser();
        void ClearUser();

        // Customer caching methods
        void CacheCustomer(Customer customer);
        Customer? GetCachedCustomer();
        void ClearCustomer();

        // Worker caching methods
        void CacheWorker(Worker worker);
        Worker? GetCachedWorker();
        void ClearWorker();

        // Combined user profile caching (User + Customer/Worker)
        void CacheUserProfile(User user, Customer? customer = null, Worker? worker = null);
        (User? user, Customer? customer, Worker? worker) GetCachedUserProfile();

        // Enhanced profile methods
        (User? user, object? profile) GetCurrentUserProfile();
        string? GetCurrentUserDisplayName();
 
        // Test data utility
        void EnsureTestDataExists();

        // Clear all cached data
        void ClearAllCache();

        // Check if specific data is cached
        bool IsUserCached();
        bool IsCustomerCached();
        bool IsWorkerCached();

        // Get current user role
        UserRole? GetCurrentUserRole();
    }
}
