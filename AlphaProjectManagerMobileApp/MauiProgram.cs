using AlphaProjectManagerMobileApp.Services.Auth;
using AlphaProjectManagerMobileApp.Services.Http;
using AlphaProjectManagerMobileApp.Services.PopupService;
using AlphaProjectManagerMobileApp.ViewModels;
using AlphaProjectManagerMobileApp.ViewModels.Home;
using AlphaProjectManagerMobileApp.ViewModels.Projects;
using AlphaProjectManagerMobileApp.Views.Auth;
using AlphaProjectManagerMobileApp.Views.Pages;
using AlphaProjectManagerMobileApp.Views.Pages.Projects;
using Microsoft.Extensions.Logging;
using ApplicationsViewModel = AlphaProjectManagerMobileApp.ViewModels.Applications.ApplicationsViewModel;
using StudentsViewModel = AlphaProjectManagerMobileApp.ViewModels.Students.StudentsViewModel;

namespace AlphaProjectManagerMobileApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        builder.Services.AddScoped<TokenAuthManager>();
        builder.Services.AddScoped<HttpService>(s => new HttpService("10.0.2.2", 8080, [], true,
            s.GetRequiredService<TokenAuthManager>()));
        builder.Services.AddSingleton<IPopupService, PopupService>();
        
        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<ProjectsViewModel>();
        builder.Services.AddTransient<ApplicationsViewModel>();
        builder.Services.AddTransient<CasesViewModel>();
        builder.Services.AddTransient<StudentsViewModel>();
        builder.Services.AddTransient<SearchViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        // ViewModels - Проекты
        builder.Services.AddTransient<ProjectDetailsViewModel>();
        builder.Services.AddTransient<EditMeetingViewModel>();
        builder.Services.AddTransient<EditCheckpointViewModel>();

        // Pages
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();

        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<ProjectsPage>();
        builder.Services.AddTransient<ApplicationsPage>();
        builder.Services.AddTransient<CasesPage>();
        builder.Services.AddTransient<StudentsPage>();
        builder.Services.AddTransient<SearchPage>();
        builder.Services.AddTransient<SettingsPage>();
        // Pages - Проекты
        builder.Services.AddTransient<ProjectDetailsPage>();
        builder.Services.AddTransient<EditMeetingPage>();
        builder.Services.AddTransient<EditCheckpointPage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}