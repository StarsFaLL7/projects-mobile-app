using System.Collections.ObjectModel;
using AlphaProjectManagerMobileApp.Models;
using AlphaProjectManagerMobileApp.Models.Cases;
using AlphaProjectManagerMobileApp.Models.Meeting;
using AlphaProjectManagerMobileApp.Services.Http;
using AlphaProjectManagerMobileApp.Services.Http.Enums;
using AlphaProjectManagerMobileApp.Services.Http.Models;
using ApiModels.Controllers.Meetings.Requests;
using ApiModels.Controllers.Meetings.Responses;
using ApiModels.Controllers.ProjectCases.Responses;
using ApiModels.Controllers.Projects.Responses;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.Entities;
using Domain.Enums;

namespace AlphaProjectManagerMobileApp.ViewModels.Projects;

public partial class ProjectDetailsViewModel : ObservableObject
{
    private readonly HttpService _http;

    [ObservableProperty]
    private Guid _projectId;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _pageTitle = "Загрузка...";

    // Вкладки
    [ObservableProperty]
    private bool _isDescriptionTabActive = true;

    [ObservableProperty]
    private bool _isMeetingsTabActive;

    [ObservableProperty]
    private bool _isCheckpointsTabActive;
    
    [ObservableProperty]
    private ProjectModel _project = new ProjectModel
    {
        Id = Guid.Empty,
        Title = string.Empty,
        Description = string.Empty,
        TeamTitle = string.Empty,
        Status = ProjectStatus.Created,
        Semester = Semester.Autumn,
        AcademicYear = 0,
        ControlPoints = [],
        Students = [],
        Meetings = []
    };
    
    private List<CaseBriefModel> _allCases = [];
    
    [ObservableProperty]
    private Guid? _selectedCaseId;

    [ObservableProperty]
    private string _selectedCaseName = "Выберите кейс...";

    // Встречи
    [ObservableProperty]
    private ObservableCollection<MeetingBriefModel> _upcomingMeetings = new();

    [ObservableProperty]
    private ObservableCollection<MeetingBriefModel> _completedMeetings = new();

    [ObservableProperty]
    private string _completedMeetingsHeader = "Завершенные";

    // Контрольные точки
    [ObservableProperty]
    private ObservableCollection<ControlPointProjectModel> _upcomingCheckpoints = new();

    [ObservableProperty]
    private ObservableCollection<ControlPointProjectModel> _completedCheckpoints = new();

    [ObservableProperty]
    private string _completedCheckpointsHeader = "Завершенные";

    public ProjectDetailsViewModel(HttpService http)
    {
        _http = http;
    }

    [RelayCommand]
    private void SwitchToDescription()
    {
        IsDescriptionTabActive = true;
        IsMeetingsTabActive = false;
        IsCheckpointsTabActive = false;
    }

    [RelayCommand]
    private void SwitchToMeetings()
    {
        IsDescriptionTabActive = false;
        IsMeetingsTabActive = true;
        IsCheckpointsTabActive = false;
    }

    [RelayCommand]
    private void SwitchToCheckpoints()
    {
        IsDescriptionTabActive = false;
        IsMeetingsTabActive = false;
        IsCheckpointsTabActive = true;
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        if (IsLoading) return;

        IsLoading = true;

        try
        {
            await LoadProjectAsync();
            
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadCasesListAsync()
    {
        var response = await _http.SendHttpRequestAsync<ProjectCaseListResponse>(new HttpRequestData
        {
            Method = HttpMethod.Get,
            EndpointPath = "api/project-cases"
        });
        if (!response.Completed)
        {
            await Shell.Current.DisplayAlert("Ошибка запроса", $"Не удалось получить список кейсов проектов. Подробнее: {response.Message}", "OK");
            return;
        }

        _allCases = response.Result!.Cases.Select(CaseBriefModel.FromApiResponse).ToList();
    }

    private async Task LoadProjectAsync()
    {
        var projectResponse = await _http.SendHttpRequestAsync<ProjectFullResponse>(new HttpRequestData
            {
                Method = HttpMethod.Get,
                EndpointPath = $"api/projects/{ProjectId}"
            });
            if (!projectResponse.Completed)
            {
                await Shell.Current.GoToAsync($"///projects");
                await Shell.Current.DisplayAlert("Ошибка запроса", $"Не удалось получить информацию о проекте. Подробнее: {projectResponse.Message}", "OK");
                return;
            }
            var project = ProjectModel.FromApiResponse(projectResponse.Result!);
            
            PageTitle = TruncateTitle(project.Title, 25);
            Project = project;
            SelectedCaseId = project.CaseId;
            SelectedCaseName = project.CaseTitle ?? "Выберите кейс...";

            // Встречи
            var allMeetings = project.Meetings;
            UpcomingMeetings = new ObservableCollection<MeetingBriefModel>(
                allMeetings.Where(m => !m.IsFinished).OrderBy(m => m.DateTime));
            
            var completed = allMeetings.Where(m => m.IsFinished).OrderByDescending(m => m.DateTime).ToList();
            CompletedMeetings = new ObservableCollection<MeetingBriefModel>(completed);
            
            if (completed.Count != 0)
            {
                var avgGrade = completed.Where(m => m.ResultMark.HasValue).Average(m => m.ResultMark!.Value);
                CompletedMeetingsHeader = $"Завершенные (ср. оценка {avgGrade:F1})";
            }

            // Контрольные точки
            var allCheckpoints = project.ControlPoints;
            UpcomingCheckpoints = new ObservableCollection<ControlPointProjectModel>(
                allCheckpoints.Where(c => !c.Completed).OrderBy(c => c.Date));
            
            var completedCp = allCheckpoints.Where(c => c.Completed).OrderByDescending(c => c.Date).ToList();
            CompletedCheckpoints = new ObservableCollection<ControlPointProjectModel>(completedCp);
            
            if (completedCp.Count != 0)
            {
                var grades = completedCp
                    .SelectMany(c => new[] { c.UrfuMark, c.CompanyMark }).ToArray();
                
                if (grades.Length > 0)
                {
                    CompletedCheckpointsHeader = $"Завершенные (ср. оценка {grades.Average():F1})";
                }
            }
    }
    
    [RelayCommand]
    private async Task SaveProjectAsync()
    {
        // Валидация
        if (string.IsNullOrWhiteSpace(Project.Title))
        {
            await Shell.Current.DisplayAlert("Ошибка", "Введите название проекта", "OK");
            return;
        }

        IsLoading = true;

        try
        {
            await Task.Delay(500); // Имитация сохранения
            await Shell.Current.DisplayAlert("Успешно", "Проект сохранен", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SelectCaseAsync()
    {
        var cases = _allCases.Select(c => $"{c.Title} ({c.Id})").ToArray();
        var result = await Shell.Current.DisplayActionSheet("Выберите кейс", "Отмена", null, cases);
        if (!string.IsNullOrEmpty(result) && result != "Отмена")
        {
            SelectedCaseName = result;
            SelectedCaseId = _allCases.FirstOrDefault(c => $"{c.Title} ({c.Id})" == result)?.Id;
        }
        SelectedCaseId = _allCases.FirstOrDefault(c => $"{c.Title} ({c.Id})" == result)?.Id;
    }

    [RelayCommand]
    private async Task AddMeetingAsync()
    {
        var response = await _http.SendHttpRequestAsync<MeetingFullResponse>(new HttpRequestData
        {
            Method = HttpMethod.Post,
            EndpointPath = $"api/meetings/in-project/{ProjectId}",
            Body = new CreateMeetingRequest
            {
                DateTime = DateTime.Now,
                TodoTasks = []
            }
        });
        if (!response.Completed)
        {
            await Shell.Current.DisplayAlert("Ошибка запроса", $"Не удалось получить список кейсов проектов. Подробнее: {response.Message}", "OK");
            return;
        }
        await Shell.Current.GoToAsync("editMeeting", new Dictionary<string, object>
        {
            { "ProjectId", ProjectId.ToString() },
            { "MeetingId", response.Result!.Id.ToString() },
            { "IsNew", true }
        });
    }

    [RelayCommand]
    private async Task EditMeetingAsync(Meeting? meeting)
    {
        if (meeting == null) return;

        await Shell.Current.GoToAsync("editMeeting", new Dictionary<string, object>
        {
            { "ProjectId", ProjectId.ToString() },
            { "MeetingId", meeting.Id.ToString() },
            { "IsNew", false }
        });
    }

    [RelayCommand]
    private async Task EditCheckpointAsync(ControlPointProjectModel? checkpoint)
    {
        if (checkpoint == null) return;

        await Shell.Current.GoToAsync("editCheckpoint", new Dictionary<string, object>
        {
            { "ProjectId", ProjectId },
            { "CheckpointId", checkpoint.Id }
        });
    }

    private string TruncateTitle(string title, int maxLength)
    {
        if (string.IsNullOrEmpty(title)) return string.Empty;
        return title.Length <= maxLength ? title : title.Substring(0, maxLength) + "...";
    }
}