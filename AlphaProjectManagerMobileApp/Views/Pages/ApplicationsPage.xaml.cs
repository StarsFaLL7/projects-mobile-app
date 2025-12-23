using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlphaProjectManagerMobileApp.ViewModels;
using ApplicationsViewModel = AlphaProjectManagerMobileApp.ViewModels.Applications.ApplicationsViewModel;

namespace AlphaProjectManagerMobileApp.Views.Pages;

public partial class ApplicationsPage : ContentPage
{
    public ApplicationsPage(ApplicationsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        if (BindingContext is ApplicationsViewModel vm)
        {
            await vm.LoadDataCommand.ExecuteAsync(null);
        }
    }
}