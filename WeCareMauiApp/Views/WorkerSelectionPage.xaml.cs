using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views;

public partial class WorkerSelectionPage : ContentPage
{
    public WorkerSelectionPage(WorkerSelectionViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;
    }
}