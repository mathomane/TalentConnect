using CommunityToolkit.Mvvm.Input;
using MauiGameLibrary.Configuration;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Input;
using WeCare.CoreLib.Models;
using WeCareMauiApp.Intefaces;
using WeCareMauiApp.Services;

namespace WeCareMauiApp.ViewModels
{
    public class CustomerSelectionViewModel : BaseViewModel
    {
        private readonly ICustomerService _customerService;
        private IDataCacheService _dataCacheService;

        public CustomerSelectionViewModel(ICustomerService customerService, IDataCacheService dataCacheService)
        {
            IsBusy = false;
            Title = "Customers";
            SelectCustomerCommand = new AsyncRelayCommand<Customer>(OnSelectCustomer);

            _customerService = customerService;
            _dataCacheService = dataCacheService;
        }
 
        public ICommand SelectCustomerCommand { get; }
        
        private ObservableCollection<Customer> _customers = new ObservableCollection<Customer>();
        public ObservableCollection<Customer> Customers
        {
            get => _customers;
            set => SetProperty(ref _customers, value);
        }

        private Customer? _selectedCustomer;
        public Customer? SelectedCustomer 
        { 
            get => _selectedCustomer;
            set => SetProperty(ref _selectedCustomer, value);
        }

        public async Task RefreshCustomerAsync()
        {
            if (IsBusy) 
            {
                Debug.WriteLine("RefreshCustomerAsync: Already busy, returning");
                return;
            }

            Debug.WriteLine("RefreshCustomerAsync: Starting...");
            IsBusy = true;
            try
            {
                var customers = await _customerService.GetAllCustomersAsync();

                Debug.WriteLine($"RefreshCustomerAsync: Retrieved {customers.Count} customers");

                // If no customers from API, add test customers for debugging
                if (customers.Count == 0)
                {
                    Debug.WriteLine("No customers from API, adding test customers");
                    customers = new List<Customer>
                    {
                        new Customer 
                        { 
                            CustomerId = 1, 
                            FirstName = "Test", 
                            LastName = "Customer 1", 
                            PhoneNumber = "+1234567890",
                           
                            Address = "123 Test Street"
                        },
                        new Customer 
                        { 
                            CustomerId = 2, 
                            FirstName = "Sample", 
                            LastName = "Customer 2", 
                            PhoneNumber = "+1234567891",
                            
                            Address = "456 Sample Avenue"
                        }
                    };
                }

                Customers = new ObservableCollection<Customer>(customers);
                Debug.WriteLine($"RefreshCustomerAsync: Set Customers collection with {Customers.Count} items");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error refreshing customers: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                await Shell.Current.DisplayAlert("Error", "Unable to load customers. Please try again.", "OK");
            }
            finally
            {
                IsBusy = false;
                Debug.WriteLine("RefreshCustomerAsync: Completed");
            }
        }

        public async void RefreshCustomers()
        {
            await RefreshCustomerAsync();
        }

        private async Task OnSelectCustomer(Customer? customer)
        {
            if (IsBusy || customer == null) return;

            IsBusy = true;
            try
            {
                // Set selected customer
                SelectedCustomer = customer;

                // Fetch complete customer data from API and cache it
                Debug.WriteLine($"Fetching complete data for customer ID: {customer.CustomerId}");
                var completeCustomerData = await _customerService.GetCustomerByIdAsync(customer.CustomerId);
                
                if (completeCustomerData != null)
                {
                    // Create a user entity for the customer
                    var user = new User
                    {
                        UserId = completeCustomerData.UserId,
                        Email = $"{completeCustomerData.FirstName.ToLower()}.{completeCustomerData.LastName.ToLower()}@wecare.com",
                        Role = WeCare.CoreLib.Models.UserRole.Customer,
                        IsVerified = true, // Default to verified for demo
                        CreatedAt = DateTime.Now
                    };
                    
                    // Cache both user and customer data using the profile method
                    _dataCacheService.CacheUserProfile(user, customer: completeCustomerData);
                    Debug.WriteLine($"Cached complete customer profile: {completeCustomerData.FirstName} {completeCustomerData.LastName}");
                }
                else
                {
                    // Fallback: create user entity for selected customer
                    var user = new User
                    {
                        UserId = customer.UserId,
                        Email = $"{customer.FirstName.ToLower()}.{customer.LastName.ToLower()}@wecare.com",
                        Role = WeCare.CoreLib.Models.UserRole.Customer,
                        IsVerified = true,
                        CreatedAt = DateTime.Now
                    };
      
                    _dataCacheService.CacheUserProfile(user, customer: customer);
                    Debug.WriteLine($"Cached selected customer profile (fallback): {customer.FirstName} {customer.LastName}");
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

        private RelayCommand? loadCustomersCommand;
        public ICommand LoadCustomersCommand => loadCustomersCommand ??= new RelayCommand(LoadCustomers);

        private void LoadCustomers()
        {
            RefreshCustomers();
        }

        public override void OnAppearing()
        {
            Debug.WriteLine("CustomerSelectionViewModel OnAppearing called");
            base.OnAppearing();

            IsBusy = false;
            SelectedCustomer = null;
            
            Debug.WriteLine("Starting to refresh customers...");
            RefreshCustomers();
        }


    }
}
