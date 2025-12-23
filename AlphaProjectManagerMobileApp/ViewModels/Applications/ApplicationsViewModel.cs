using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AlphaProjectManagerMobileApp.ViewModels.Applications;

public partial class ApplicationsViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private ObservableCollection<ApplicationItem> _applications = new();

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        if (IsLoading) return;

        IsLoading = true;

        try
        {
            await Task.Delay(300);

            Applications = new ObservableCollection<ApplicationItem>
            {
                new ApplicationItem
                {
                    Id = 1,
                    Title = "Разработка веб-приложения для автоматизации учета работы с ВУЗами в рамках проектной деятельности",
                    TeamName = "Pelmeshki",
                    NewMessagesCount = 1,
                    CreatedDate = new DateTime(2025, 9, 22),
                    Status = ApplicationStatus.New
                },
                new ApplicationItem
                {
                    Id = 2,
                    Title = "Разработка веб-приложения для автоматизации учета работы с ВУЗами в рамках проектной деятельности",
                    TeamName = "Kotletki",
                    NewMessagesCount = 0,
                    CreatedDate = new DateTime(2025, 9, 20),
                    Status = ApplicationStatus.Rejected
                }
            };
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task OpenDetailsAsync(ApplicationItem item)
    {
        if (item == null) return;

        await Shell.Current.GoToAsync($"applications/details", new Dictionary<string, object>
        {
            { "Application", item }
        });
    }

    [RelayCommand]
    private async Task ShowInfoAsync(ApplicationItem item)
    {
        if (item == null) return;
        
        await Shell.Current.DisplayAlert("Информация о заявке", 
            $"Заявка от команды \"{item.TeamName}\"\nСтатус: {item.StatusText}", "OK");
    }
}