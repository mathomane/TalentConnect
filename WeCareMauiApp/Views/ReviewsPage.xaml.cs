namespace WeCareMauiApp.Views
{
    public partial class ReviewsPage : ContentPage
    {
        public ReviewsPage()
        {
            InitializeComponent();
            BindingContext = new ViewModels.ReviewsViewModel();
        }
    }
}