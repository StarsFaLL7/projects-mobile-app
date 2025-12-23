using AlphaProjectManagerMobileApp.ViewModels.Projects;

namespace AlphaProjectManagerMobileApp.Views.Pages.Projects;

[QueryProperty(nameof(ProjectId), "ProjectId")]
[QueryProperty(nameof(MeetingId), "MeetingId")]
public partial class EditMeetingPage : ContentPage
{
    private readonly EditMeetingViewModel _viewModel;

    public Guid ProjectId
    {
        set => _viewModel.ProjectId = value;
    }

    public Guid MeetingId
    {
        set => _viewModel.MeetingId = value;
    }

    public EditMeetingPage(EditMeetingViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadDataCommand.ExecuteAsync(null);
    }
}