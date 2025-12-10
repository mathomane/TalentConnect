 namespace WeCareMauiApp.ViewModels
{
    public class ReviewsViewModel : BaseViewModel
    {
        public ReviewsViewModel()
        {
            Title = "Reviews";
            LoadReviews();
        }

        private async void LoadReviews()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                // TODO: Load reviews from API or database
                await Task.Delay(1000); // Simulate loading
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Unable to load reviews: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}