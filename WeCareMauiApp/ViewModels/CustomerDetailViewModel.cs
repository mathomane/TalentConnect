using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using WeCare.CoreLib.Models;

namespace WeCareMauiApp.ViewModels
{
    [QueryProperty(nameof(CustomerId), "customerId")]
    public class CustomerDetailViewModel : BaseViewModel
    {
        private Customer? customer;
        private int customerId;

        public CustomerDetailViewModel()
        {
            Title = "Customer Details";
            LoadCustomerCommand = new AsyncRelayCommand(OnLoadCustomer);
            ContactCustomerCommand = new AsyncRelayCommand(OnContactCustomer);
            BookServiceCommand = new AsyncRelayCommand(OnBookService);
        }

        public Customer? Customer
        {
            get => customer;
            set => SetProperty(ref customer, value);
        }

        public int CustomerId
        {
            get => customerId;
            set
            {
                SetProperty(ref customerId, value);
                _ = Task.Run(async () => await OnLoadCustomer());
            }
        }

        public ICommand LoadCustomerCommand { get; }
        public ICommand ContactCustomerCommand { get; }
        public ICommand BookServiceCommand { get; }

        private async Task OnLoadCustomer()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                // TODO: Replace with actual API call
                // For now, using sample data
                Customer = GetSampleCustomer(CustomerId);
                Title = $"{Customer?.FirstName} {Customer?.LastName}";
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Unable to load customer: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnContactCustomer()
        {
            if (Customer == null) return;

            string action = await Shell.Current.DisplayActionSheet(
                "Contact Customer",
                "Cancel",
                null,
                $"Call {Customer.PhoneNumber}",
                "Send Message");

            switch (action)
            {
                case var call when call?.StartsWith("Call") == true:
                    // TODO: Implement phone call
                    await Shell.Current.DisplayAlert("Call", $"Calling {Customer.PhoneNumber}", "OK");
                    break;
                case "Send Message":
                    // TODO: Implement messaging
                    await Shell.Current.DisplayAlert("Message", "Open messaging interface", "OK");
                    break;
            }
        }

        private async Task OnBookService()
        {
            if (Customer == null) return;

            // TODO: Navigate to booking page
            await Shell.Current.DisplayAlert("Booking", "Navigate to booking interface", "OK");
        }

        private Customer? GetSampleCustomer(int id)
        {
            var customers = new List<Customer>
            {
                new Customer
                {
                    CustomerId = 1,
                    FirstName = "John",
                    LastName = "Adwin",
                    PhoneNumber = "087 756 9129",
                    Address = "Cape Town CPT",
                    CreatedAt = DateTime.Now.AddDays(-30)
                },
                new Customer
                {
                    CustomerId = 2,
                    FirstName = "Jane",
                    LastName = "Sample",
                    PhoneNumber = "087 294 3897",
                    Address = "Simons Town",
                    CreatedAt = DateTime.Now.AddDays(-15)
                },
                new Customer
                {
                    CustomerId = 3,
                    FirstName = "Michael",
                    LastName = "Johnson",
                    PhoneNumber = "065 123 4567",
                    Address = "Blouberg",
                    CreatedAt = DateTime.Now.AddDays(-7)
                },
                new Customer
                {
                    CustomerId = 4,
                    FirstName = "Emily",
                    LastName = "Davis",
                    PhoneNumber = "061 234 5678",
                    Address = "Hout Bay",
                    CreatedAt = DateTime.Now.AddDays(-3)
                }
            };

            return customers.FirstOrDefault(c => c.CustomerId == id);
        }
    }
}