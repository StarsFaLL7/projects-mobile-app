using CommunityToolkit.Mvvm.ComponentModel;

namespace AlphaProjectManagerMobileApp.Controls.CheckpointPopup.Models;

public partial class CheckpointEditModel : ObservableObject
{
    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private DateOnly _date = DateOnly.FromDateTime(DateTime.Today);
}