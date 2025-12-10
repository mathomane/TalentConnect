using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Input;
using WeCare.CoreLib.Models;

namespace WeCareMauiApp.ViewModels
{
    public class CustomerListViewModel : BaseViewModel
    {
        public CustomerListViewModel()
        {
            Title = "Customers";
            Customers = new ObservableCollection<Customer>();
            LoadCustomersCommand = new AsyncRelayCommand(OnLoadCustomers);
            CustomerSelectedCommand = new AsyncRelayCommand<Customer>(OnCustomerSelected);

            // Load data when initialized
            _ = Task.Run(async () => await OnLoadCustomers());
        }

        public ObservableCollection<Customer> Customers { get; }
        public ICommand LoadCustomersCommand { get; }
        public ICommand CustomerSelectedCommand { get; }

        private async Task OnLoadCustomers()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                Customers.Clear();

                // TODO: Replace with actual API call
                // For now, adding sample data for design purposes
                var sampleCustomers = GetSampleCustomers();

                foreach (var customer in sampleCustomers)
                {
                    Customers.Add(customer);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Unable to load customers: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnCustomerSelected(Customer? customer)
        {
            if (customer == null || IsBusy) return;

            IsBusy = true;
            try
            {
                await Shell.Current.GoToAsync($"JobDetail?customerId={customer.CustomerId}");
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

        private List<Customer> GetSampleCustomers()
        {
            return new List<Customer>
            {
                new Customer
                {
                    CustomerId = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    PhoneNumber = "123-456-7890",
                    Address = "123 Main St, New York, NY 10001",
                    CreatedAt = DateTime.Now.AddDays(-30)
                },
                new Customer
                {
                    CustomerId = 2,
                    FirstName = "Jane",
                    LastName = "Smith",
                    PhoneNumber = "987-654-3210",
                    Address = "456 Oak Ave, Los Angeles, CA 90210",
                    CreatedAt = DateTime.Now.AddDays(-15)
                },
                new Customer
                {
                    CustomerId = 3,
                    FirstName = "Michael",
                    LastName = "Johnson",
                    PhoneNumber = "555-123-4567",
                    Address = "789 Pine St, Chicago, IL 60601",
                    CreatedAt = DateTime.Now.AddDays(-7)
                },
                new Customer
                {
                    CustomerId = 4,
                    FirstName = "Emily",
                    LastName = "Davis",
                    PhoneNumber = "444-555-6666",
                    Address = "321 Elm Dr, Houston, TX 77001",
                    CreatedAt = DateTime.Now.AddDays(-3)
                }
            };
        }
    }
}