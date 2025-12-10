using System.Collections.Generic;
using Microsoft.Maui.Controls;
using WeCareMauiApp.ViewModels;

namespace WeCareMauiApp.Views;

public partial class ServiceDetailsPage : ContentPage, IQueryAttributable
{
    private readonly ServiceDetailsViewModel _viewModel;

    public ServiceDetailsPage(ServiceDetailsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    // Receive query parameters from Shell navigation
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query == null) return;

        if (query.TryGetValue("category", out var categoryObj) && categoryObj is string category)
        {
            _viewModel.Initialize(Uri.UnescapeDataString(category));
        }
    }
}