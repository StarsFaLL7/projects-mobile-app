using System.Collections.ObjectModel;
using AlphaProjectManagerMobileApp.Services.Http;
using AlphaProjectManagerMobileApp.Services.Http.Models;
using AlphaProjectManagerMobileApp.Services.PopupService;
using ApiModels.Controllers.Projects.Requests;
using ApiModels.Controllers.Projects.Responses;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AlphaProjectManagerMobileApp.ViewModels.Projects;

public partial class ProjectsViewModel : ObservableObject
{
    private readonly HttpService _http;
    private readonly IPopupService _popupService;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private ObservableCollection<ProjectItem> _projects = new();

    public ProjectsViewModel(HttpService http, IPopupService popupService)
    {
        _http = http;
        _popupService = popupService;
    }
    
    [RelayCommand]
    private async Task LoadDataAsync()
    {
        if (IsLoading)
        {
            return;
        }
        IsLoading = true;
        try
        {
            var response = await _http.SendHttpRequestAsync<ProjectBriefListResponse>(new HttpRequestData
            {
                Method = HttpMethod.Get,
                EndpointPath = "api/projects"
            });
            if (!response.Completed)
            {
                await Shell.Current.DisplayAlert("Ошибка запроса", $"Не удалось получить список проектов. Подробнее: {response.Message}", "OK");
                await Shell.Current.GoToAsync("main");
                return;
            }
            Projects = new ObservableCollection<ProjectItem>(response.Result!.Projects.Select(ProjectItem.FromBriefResponse));
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task CreateProjectAsync()
    {
        var response = await _http.SendHttpRequestAsync<ProjectBriefResponse>(new HttpRequestData
        {
            Method = HttpMethod.Post,
            EndpointPath = "api/projects",
            Body = new CreateNewProjectRequest
            {
                Title = "Новый проект",
                Description = "",
                TeamTitle = ""
            }
        });
        if (!response.Completed)
        {
            await Shell.Current.DisplayAlert("Ошибка запроса", $"Не удалось создать новый проект. Подробнее: {response.Message}", "OK");
        }
        else
        {
            await Shell.Current.GoToAsync($"///projects/details?projectId={response.Result!.Id}");
        }
    }

    [RelayCommand]
    private async Task ImportAsync()
    {
        var login = await _popupService.ShowTeamProLoginPopupAsync();
        if (login is { IsConfirmed: true })
        {
            var response = await _http.SendHttpRequestAsync<ImportProjectsResponse>(new HttpRequestData
            {
                Method = HttpMethod.Post,
                EndpointPath = "api/projects/import-from-team-pro",
                Body = new ImportProjectsFromTeamProRequest
                {
                    Login = login.Login ?? "",
                    Password = login.Password ?? ""
                }
            });
            if (!response.Completed)
            {
                await Shell.Current.DisplayAlert("Ошибка запроса", $"Не удалось импортировать проекты. Подробнее: {response.Message}", "OK");
            }
            else
            {
                await Shell.Current.DisplayAlert("Успешно", $"Было добавлено проектов: {response.Result!.CreatedProjects.Count}, " +
                                                            $"и обновлено проектов: {response.Result.UpdatedProjects.Count}.", "OK");
                await LoadDataAsync();
            }
        }
    }

    [RelayCommand]
    private async Task OpenProjectAsync(ProjectItem? project)
    {
        if (project == null)
        {
            return;
        }
    
        await Shell.Current.GoToAsync($"///projects/details?projectId={project.Id}");
    }
}