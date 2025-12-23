using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlphaProjectManagerMobileApp.ViewModels.Students;

namespace AlphaProjectManagerMobileApp.Views.Pages;

public partial class StudentsPage : ContentPage
{
    public StudentsPage(StudentsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        if (BindingContext is StudentsViewModel vm)
        {
            await vm.LoadDataCommand.ExecuteAsync(null);
        }
    }
}