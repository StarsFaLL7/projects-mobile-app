using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlphaProjectManagerMobileApp.ViewModels;

namespace AlphaProjectManagerMobileApp.Views.Auth;

public partial class RegisterPage : ContentPage
{
    public RegisterPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        viewModel.Title = "Регистрация";
    }
}