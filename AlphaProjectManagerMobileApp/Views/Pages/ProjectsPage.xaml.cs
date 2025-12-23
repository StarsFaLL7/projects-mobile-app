using System.Linq;
using AlphaProjectManagerMobileApp.ViewModels;
using AlphaProjectManagerMobileApp.ViewModels.Projects;

namespace AlphaProjectManagerMobileApp.Views.Pages;

public partial class ProjectsPage : ContentPage
{
    private ProjectsViewModel _viewModel;

    public ProjectsPage(ProjectsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_viewModel.Projects.Count == 0)
        {
            await _viewModel.LoadDataCommand.ExecuteAsync(null);
        }
    }

    private void OnMenuButtonClicked(object? sender, EventArgs e)
    {
        if (Shell.Current != null)
        {
            Shell.Current.FlyoutIsPresented = true;
        }
    }

    private async void OnProjectTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is ProjectItem selectedProject)
        {
            await _viewModel.OpenProjectCommand.ExecuteAsync(selectedProject);
        }
    }
}
