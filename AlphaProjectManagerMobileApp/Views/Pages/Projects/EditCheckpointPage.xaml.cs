using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlphaProjectManagerMobileApp.ViewModels.Projects;

namespace AlphaProjectManagerMobileApp.Views.Pages.Projects;

[QueryProperty(nameof(ProjectId), "ProjectId")]
[QueryProperty(nameof(CheckpointId), "CheckpointId")]
public partial class EditCheckpointPage : ContentPage
{
    private readonly EditCheckpointViewModel _viewModel;

    public int ProjectId
    {
        set => _viewModel.ProjectId = value;
    }

    public int CheckpointId
    {
        set => _viewModel.CheckpointId = value;
    }

    public EditCheckpointPage(EditCheckpointViewModel viewModel)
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