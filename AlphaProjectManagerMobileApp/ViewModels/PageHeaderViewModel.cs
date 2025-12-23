using AlphaProjectManagerMobileApp.Utility.AsyncCommands;

namespace AlphaProjectManagerMobileApp.ViewModels;

public class PageHeaderViewModel
{
    public AsyncCommand OpenMenuCommand { get; }

    public string Title { get; } = "";
}