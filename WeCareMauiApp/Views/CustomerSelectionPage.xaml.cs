using System.Diagnostics;
using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views;

public partial class CustomerSelectionPage : ContentPage
{
    private CustomerSelectionViewModel _viewModel;

    public CustomerSelectionPage(CustomerSelectionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;
        Debug.WriteLine("CustomerSelectionPage constructor called");
    }

    public CustomerSelectionPage()
    {
        InitializeComponent();
        BindingContext = new ViewModels.JobSelectionViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Debug.WriteLine("CustomerSelectionPage OnAppearing called");
        _viewModel?.OnAppearing();
    }
}