using System.Collections.ObjectModel;
using AlphaProjectManagerMobileApp.Models;
using AlphaProjectManagerMobileApp.Models.Meeting;
using AlphaProjectManagerMobileApp.Services.Http;
using AlphaProjectManagerMobileApp.Services.Http.Enums;
using AlphaProjectManagerMobileApp.Services.Http.Models;
using ApiModels.Controllers.Meetings.Responses;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AlphaProjectManagerMobileApp.ViewModels.Projects;

public partial class EditMeetingViewModel : ObservableObject
{
    private readonly HttpService _http;

    [ObservableProperty]
    private Guid _projectId;

    [ObservableProperty]
    private Guid _meetingId;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _pageTitle = "Встреча";
    
    [ObservableProperty]
    private string _description = string.Empty;
    
    [ObservableProperty]
    private int? _resultMark = null;
    
    [ObservableProperty]
    private bool _isFinished = false;

    [ObservableProperty]
    private DateTime _meetingDate = DateTime.Today;

    [ObservableProperty]
    private TimeSpan _meetingTime = new TimeSpan(12, 0, 0);
    
    [ObservableProperty]
    private ObservableCollection<TodoTaskModel> _tasks = [];
    
    [ObservableProperty]
    private ObservableCollection<AttendanceInfoModel> _studentAttendances = [];
    
    [ObservableProperty]
    private ObservableCollection<AttendanceInfoModel> _tutorAttendances = [];

    public EditMeetingViewModel(HttpService http)
    {
        _http = http;
    }
    
    [RelayCommand]
    private async Task LoadDataAsync()
    {
        IsLoading = true;

        try
        {
            var response = await _http.SendHttpRequestAsync<MeetingFullResponse>(new HttpRequestData
            {
                Method = HttpMethod.Get,
                EndpointPath = $"api/meetings/{MeetingId}"
            });
            if (!response.Completed)
            {
                await Shell.Current.DisplayAlert("Ошибка запроса", $"Не удалось получить информацию о встрече. Подробнее: {response.Message}", "OK");
                await Shell.Current.GoToAsync($"///projects/details?projectId={ProjectId}");
                return;
            }
            
            MeetingDate = response.Result!.DateTime;
            MeetingTime = response.Result.DateTime.TimeOfDay;
            PageTitle = $"Встреча {MeetingDate:dd.MM.yyyy} {MeetingTime:HH:mm}";
            Description = response.Result.Description;
            ResultMark = response.Result.ResultMark;
            IsFinished = response.Result.IsFinished;
            
            Tasks = new ObservableCollection<TodoTaskModel>(response.Result.TodoTasks.Select(TodoTaskModel.FromTodoTask));
            StudentAttendances = new ObservableCollection<AttendanceInfoModel>(response.Result.StudentAttendances.Select(AttendanceInfoModel.FromApiResponse));
            TutorAttendances = new ObservableCollection<AttendanceInfoModel>(response.Result.TutorAttendances.Select(AttendanceInfoModel.FromApiResponse));
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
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

    [RelayCommand]
    private async Task AddTaskAsync()
    {
        var result = await Shell.Current.DisplayPromptAsync(
            "Новая задача",
            "Введите название задачи:",
            "Добавить",
            "Отмена",
            placeholder: "Название задачи");

        if (!string.IsNullOrWhiteSpace(result))
        {
            Tasks.Add(new TodoTaskModel()
            {
                Id = Guid.NewGuid(),
                Title = result,
                IsCompleted = false
            });
        }
    }

    [RelayCommand]
    private async Task DeleteTaskAsync(TodoTaskModel? task)
    {
        if (task == null) return;

        var confirm = await Shell.Current.DisplayAlert(
            "Удаление",
            $"Удалить задачу \"{task.Title}\"?",
            "Удалить",
            "Отмена");

        if (confirm)
        {
            Tasks.Remove(task);
        }
    }
}