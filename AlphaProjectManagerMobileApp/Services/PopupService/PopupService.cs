using AlphaProjectManagerMobileApp.Controls.CheckpointPopup;
using AlphaProjectManagerMobileApp.Controls.CheckpointPopup.Models;
using AlphaProjectManagerMobileApp.Controls.TeamProLoginPopup;
using AlphaProjectManagerMobileApp.Controls.TeamProLoginPopup.Models;
using AlphaProjectManagerMobileApp.ViewModels.Home;

namespace AlphaProjectManagerMobileApp.Services.PopupService;

public class PopupService : IPopupService
{
    public async Task<ControlPointItemView?> ShowEditCheckpointPopupAsync(ControlPointItemView checkpoint, bool isNew = false)
    {
        var tcs = new TaskCompletionSource<ControlPointItemView?>();

        var model = new CheckpointEditModel
        {
            Title = checkpoint.Title,
            Date = checkpoint.Date
        };

        var popup = new EditCheckpointPopup(model);
        
        var popupPage = new ContentPage
        {
            BackgroundColor = Color.FromArgb("#80000000"),
            Content = popup
        };

        popup.OnCompleted += (s, result) =>
        {
            if (result.IsSaved)
            {
                tcs.SetResult(new ControlPointItemView
                {
                    Id = checkpoint.Id,
                    Title = result.Title,
                    Date = result.Date
                });
            }
            else
            {
                tcs.SetResult(null);
            }
            
            Application.Current?.MainPage?.Navigation.PopModalAsync();
        };

        await Application.Current!.MainPage!.Navigation.PushModalAsync(popupPage);

        return await tcs.Task;
    }

    public async Task<TeamProjectLoginResult?> ShowTeamProLoginPopupAsync()
    {
        var tcs = new TaskCompletionSource<TeamProjectLoginResult?>();
        
        var popup = new TeamProjectLoginPopup(new TeamProjectLoginModel());
        var popupPage = new ContentPage
        {
            BackgroundColor = Color.FromArgb("#80000000"),
            Content = popup
        };

        popup.OnCompleted += (s, result) =>
        {
            tcs.SetResult(result);
            Application.Current?.MainPage?.Navigation.PopModalAsync();
        };

        await Application.Current!.MainPage!.Navigation.PushModalAsync(popupPage);

        return await tcs.Task;
    }
}