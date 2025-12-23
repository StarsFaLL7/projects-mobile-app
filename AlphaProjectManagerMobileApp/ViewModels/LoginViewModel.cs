using System.Windows.Input;
using AlphaProjectManagerMobileApp.Services.Auth;
using AlphaProjectManagerMobileApp.Services.Http;
using AlphaProjectManagerMobileApp.Services.Http.Models;
using AlphaProjectManagerMobileApp.Utility;
using AlphaProjectManagerMobileApp.Utility.AsyncCommands;
using AlphaProjectManagerMobileApp.Views.Auth;
using ApiModels.Controllers.Authorization.Requests;
using ApiModels.Controllers.Authorization.Responses;

namespace AlphaProjectManagerMobileApp.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly HttpService _http;
    private readonly TokenAuthManager _tokenAuthManager;

    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string FullName { get; set; } = "";

    public ICommand LoginCommand { get; }
    public ICommand RegisterCommand { get; }
    public ICommand NavigateToRegisterCommand { get; }
    public ICommand NavigateToLoginCommand { get; }

    public LoginViewModel(HttpService http, TokenAuthManager tokenAuthManager)
    {
        _http = http;
        _tokenAuthManager = tokenAuthManager;

        LoginCommand = new AsyncCommand(async () => await Login());
        RegisterCommand = new AsyncCommand(async () => await Register());
        NavigateToRegisterCommand = new AsyncCommand(async () => await NavigateToRegister());
        NavigateToLoginCommand = new AsyncCommand(async () => await NavigateToLogin());
    }

    private async Task<bool> Login()
    {
        var result = await _http.SendHttpRequestAsync<LoginResponse>(new HttpRequestData
        {
            Method = HttpMethod.Post,
            EndpointPath = "api/auth/login",
            Body = new LoginRequest
            {
                Email = Email,
                Password = Password
            }
        });
        if (result.Completed && result.Result != null)
        {
            _tokenAuthManager.SetAccessToken(result.Result.AccessToken);
            Preferences.Set(PreferencesKeys.UserFullname, result.Result.Fullname);
            Application.Current!.MainPage = new AppShell();
            return true;
        }
        
        await Application.Current!.MainPage!.DisplayAlert("Ошибка", $"Неверный логин или пароль. {result.Message}", "OK");
        return false;
    }

    private async Task NavigateToRegister()
    {
        Title = "Регистрация";
        var nav = Application.Current!.MainPage?.Navigation;
        if (nav != null)
        {
            await nav.PushAsync(new RegisterPage(this));
        }
    }

    private async Task NavigateToLogin()
    {
        Title = "Авторизация";
        var nav = Application.Current!.MainPage?.Navigation;
        if (nav != null && nav.NavigationStack.Count > 1)
        {
            await nav.PopToRootAsync();
        }
    }

    private async Task Register()
    {
        var result = await _http.SendHttpRequestAsync<RegisterResponse>(new HttpRequestData
        {
            Method = HttpMethod.Post,
            EndpointPath = "api/auth/register",
            Body = new RegisterRequest
            {
                Email = Email,
                Password = Password,
                IsTutor = false,
                FirstName = FullName
            }
        });
        if (result.Completed && result.Result != null)
        {
            _tokenAuthManager.SetAccessToken(result.Result.AccessToken);
            Preferences.Set(PreferencesKeys.UserFullname, FullName);
            Preferences.Set(PreferencesKeys.UserId, result.Result.UserId.ToString());
            Application.Current!.MainPage = new AppShell();
            return;
        }
        
        await Application.Current!.MainPage!.DisplayAlert("Ошибка", $"Произошла ошибка во время регистрации: {result.Message}", "OK");
    }
}
