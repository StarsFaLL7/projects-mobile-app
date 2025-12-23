using AlphaProjectManagerMobileApp.Utility;
using AlphaProjectManagerMobileApp.ViewModels;
using AlphaProjectManagerMobileApp.Views.Auth;

namespace AlphaProjectManagerMobileApp;

public partial class App : Application
{
    public App(LoginViewModel loginViewModel)
    {
        InitializeComponent();
        
        var token = Preferences.Get(PreferencesKeys.AccessToken, null);
        
        if (string.IsNullOrEmpty(token))
        {
            MainPage = new NavigationPage(new LoginPage(loginViewModel));
        }
        else
        {
            MainPage = new AppShell();
        }
    }
}