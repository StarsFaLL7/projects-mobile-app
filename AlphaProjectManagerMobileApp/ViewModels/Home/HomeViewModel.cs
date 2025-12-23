using System.Collections.ObjectModel;
using AlphaProjectManagerMobileApp.Models;
using AlphaProjectManagerMobileApp.Models.Meeting;
using AlphaProjectManagerMobileApp.Services.Http;
using AlphaProjectManagerMobileApp.Services.Http.Enums;
using AlphaProjectManagerMobileApp.Services.Http.Models;
using AlphaProjectManagerMobileApp.Services.PopupService;
using ApiModels.Controllers.ControlPoints.Requests;
using ApiModels.Controllers.ControlPoints.Responses;
using ApiModels.Controllers.Meetings.Responses;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AlphaProjectManagerMobileApp.ViewModels.Home;

public partial class HomeViewModel : ObservableObject
{
    private readonly IPopupService _popupService;
    private readonly HttpService _http;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isMeetingsTabActive = true;

    [ObservableProperty]
    private bool _isCheckpointsTabActive;

    [ObservableProperty]
    private ObservableCollection<MeetingBriefModel> _meetings = new();

    [ObservableProperty]
    private ObservableCollection<ControlPointItemView> _controlPoints = new();

    public HomeViewModel(IPopupService popupService, HttpService http)
    {
        _popupService = popupService;
        _http = http;
    }

    [RelayCommand]
    private void SwitchToMeetings()
    {
        IsMeetingsTabActive = true;
        IsCheckpointsTabActive = false;
    }

    [RelayCommand]
    private void SwitchToCheckpoints()
    {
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
            await LoadMeetingsAsync();
            await LoadControlPointsAsync();
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadMeetingsAsync()
    {
        var responseMeetings = await _http.SendHttpRequestAsync<MeetingBriefListResponse>(new HttpRequestData
        {
            Method = HttpMethod.Get,
            EndpointPath = "api/meetings/upcoming"
        });
        if (!responseMeetings.Completed)
        {
            await Shell.Current.DisplayAlert("Ошибка запроса", $"Не удалось получить список встреч. Подробнее: {responseMeetings.Message}", "OK");
        }
        else
        {
            Meetings = new ObservableCollection<MeetingBriefModel>(responseMeetings.Result!.Meetings.Select(MeetingBriefModel.FromApiResponse));
        }
    }
    
    private async Task LoadControlPointsAsync()
    {
        var responseControlPoints = await _http.SendHttpRequestAsync<ControlPointListResponse>(new HttpRequestData
        {
            Method = HttpMethod.Get,
            EndpointPath = "api/control-points"
        });
        if (!responseControlPoints.Completed)
        {
            await Shell.Current.DisplayAlert("Ошибка запроса", $"Не удалось получить список контрольных точек. Подробнее: {responseControlPoints.Message}", "OK");
        }
        else
        {
            ControlPoints = new ObservableCollection<ControlPointItemView>(responseControlPoints.Result!.ControlPoints.Select(ControlPointItemView.FromApiResponse));
        }
    }
    
    [RelayCommand]
    private async Task OpenMeetingAsync(MeetingBriefModel meeting)
    {
        if (meeting == null)
        {
            return;
        }
        
        await Shell.Current.GoToAsync($"meeting/details", new Dictionary<string, object>
        {
            { "Meeting", meeting }
        });
    }

    [RelayCommand]
    private async Task EditCheckpointAsync(ControlPointItemView checkpoint)
    {
        var result = await _popupService.ShowEditCheckpointPopupAsync(checkpoint);
        
        if (result != null)
        {
            var responseSave = await _http.SendHttpRequestAsync<ControlPointResponse>(new HttpRequestData
            {
                Method = HttpMethod.Put,
                EndpointPath = $"api/control-points/{result.Id}",
                Body = new UpdateControlPointRequest
                {
                    Title = result.Title,
                    Date = result.Date,
                    UpdateInAllProjects = true
                }
            });
            if (!responseSave.Completed)
            {
                await Shell.Current.DisplayAlert("Ошибка запроса", $"Не удалось сохранить контрольную точку. Подробнее: {responseSave.Message}", "OK");
            }
            else
            {
                await LoadControlPointsAsync();
            }
        }
    }

    [RelayCommand]
    private async Task AddCheckpointAsync()
    {
        var newCheckpoint = new ControlPointItemView
        {
            Id = Guid.NewGuid(),
            Title = "",
            Date = DateOnly.FromDateTime(DateTime.Today)
        };

        var result = await _popupService.ShowEditCheckpointPopupAsync(newCheckpoint, isNew: true);
        
        if (result != null)
        {
            var responseCreate = await _http.SendHttpRequestAsync<ControlPointResponse>(new HttpRequestData
            {
                Method = HttpMethod.Post,
                EndpointPath = "api/control-points",
                Body = new CreateControlPointRequest
                {
                    Title = result.Title ?? "Контрольная точка",
                    Date = result.Date,
                    CreateInAllProjects = true,
                }
            });
            if (!responseCreate.Completed)
            {
                await Shell.Current.DisplayAlert("Ошибка запроса", $"Не удалось сохранить контрольную точку. Подробнее: {responseCreate.Message}", "OK");
            }
            else
            {
                ControlPoints.Add(result);
            }
        }
    }
}