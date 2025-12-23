using AlphaProjectManagerMobileApp.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AlphaProjectManagerMobileApp.ViewModels.Projects;

public partial class EditCheckpointViewModel : ObservableObject
{
    [ObservableProperty]
    private int _projectId;

    [ObservableProperty]
    private int _checkpointId;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _pageTitle = "Контрольная точка";

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private DateTime _checkpointDate = DateTime.Today;

    [ObservableProperty]
    private string _notes = string.Empty;

    [ObservableProperty]
    private string _videoUrl = string.Empty;

    [ObservableProperty]
    private string _companyGrade = string.Empty;

    [ObservableProperty]
    private string _universityGrade = string.Empty;

    [ObservableProperty]
    private string _selectedStatusName = "Предстоит";

    public bool HasVideoUrl => !string.IsNullOrWhiteSpace(VideoUrl);

    partial void OnVideoUrlChanged(string value)
    {
        OnPropertyChanged(nameof(HasVideoUrl));
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        IsLoading = true;

        try
        {
            await Task.Delay(200);

            // Mock данные
            PageTitle = "Контрольная точка 3";
            Title = "Контрольная точка 3";
            CheckpointDate = new DateTime(2025, 12, 16);
            Notes = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Nam gravida venenatis accumsan. In mi massa, tempus";
            VideoUrl = "https://some-url.com/video238981729";
            CompanyGrade = "100";
            UniversityGrade = "80";
            SelectedStatusName = "Предстоит";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SelectStatusAsync()
    {
        var statuses = new[] { "Предстоит", "Завершена", "Пропущена" };
        var result = await Shell.Current.DisplayActionSheet("Выберите статус", "Отмена", null, statuses);

        if (!string.IsNullOrEmpty(result) && result != "Отмена")
        {
            SelectedStatusName = result;
        }
    }

    [RelayCommand]
    private async Task OpenVideoLinkAsync()
    {
        if (string.IsNullOrWhiteSpace(VideoUrl)) return;

        try
        {
            await Launcher.OpenAsync(new Uri(VideoUrl));
        }
        catch
        {
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось открыть ссылку", "OK");
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            await Shell.Current.DisplayAlert("Ошибка", "Введите название контрольной точки", "OK");
            return;
        }

        // Валидация оценок
        if (!string.IsNullOrWhiteSpace(CompanyGrade) && 
            (!int.TryParse(CompanyGrade, out var cg) || cg < 0 || cg > 100))
        {
            await Shell.Current.DisplayAlert("Ошибка", "Оценка компании должна быть от 0 до 100", "OK");
            return;
        }

        if (!string.IsNullOrWhiteSpace(UniversityGrade) && 
            (!int.TryParse(UniversityGrade, out var ug) || ug < 0 || ug > 100))
        {
            await Shell.Current.DisplayAlert("Ошибка", "Оценка УрФУ должна быть от 0 до 100", "OK");
            return;
        }

        IsLoading = true;

        try
        {
            await Task.Delay(500);
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsLoading = false;
        }
    }
}