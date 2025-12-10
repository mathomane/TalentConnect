using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;

namespace WeCareMauiApp.ViewModels
{
    public class RoleSelectionViewModel : BaseViewModel
    {
        public RoleSelectionViewModel()
        {
            Title = "Welcome to WeCare";
            SelectCustomerCommand = new AsyncRelayCommand(OnSelectCustomer);
            SelectWorkerCommand = new AsyncRelayCommand(OnSelectWorker);
        }

        public ICommand SelectCustomerCommand { get; }
        public ICommand SelectWorkerCommand { get; }

        private async Task OnSelectCustomer()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                // Store user role for app-wide access
                Preferences.Set("UserRole", "Customer");

                // Update the AppShell tab visibility
                if (Shell.Current is AppShell appShell)
                {
                    appShell.UpdateTabVisibility();
                }

                // Navigate to Customer Selection
                await Shell.Current.GoToAsync("CustomerSelection");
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

        private async Task OnSelectWorker()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                // Store user role for app-wide access
                Preferences.Set("UserRole", "Worker");

                // Update the AppShell tab visibility
                if (Shell.Current is AppShell appShell)
                {
                    appShell.UpdateTabVisibility();
                }

                // Navigate to main tabs with Home as default
                await Shell.Current.GoToAsync("WorkerSelection");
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
    }
}