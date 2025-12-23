using CommunityToolkit.Mvvm.ComponentModel;

namespace AlphaProjectManagerMobileApp.Controls.TeamProLoginPopup.Models;

public partial class TeamProjectLoginModel : ObservableObject
{
    [ObservableProperty]
    private string _login = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;
}