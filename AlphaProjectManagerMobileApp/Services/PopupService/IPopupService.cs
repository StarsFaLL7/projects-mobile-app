using AlphaProjectManagerMobileApp.Controls.TeamProLoginPopup.Models;
using AlphaProjectManagerMobileApp.ViewModels.Home;

namespace AlphaProjectManagerMobileApp.Services.PopupService;

public interface IPopupService
{
    Task<ControlPointItemView?> ShowEditCheckpointPopupAsync(ControlPointItemView checkpoint, bool isNew = false);
    
    Task<TeamProjectLoginResult?> ShowTeamProLoginPopupAsync();
}