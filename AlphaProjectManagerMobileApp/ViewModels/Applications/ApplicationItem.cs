namespace AlphaProjectManagerMobileApp.ViewModels.Applications;

public class ApplicationItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public int NewMessagesCount { get; set; }
    public DateTime CreatedDate { get; set; }
    public ApplicationStatus Status { get; set; }

    public string StatusText => Status switch
    {
        ApplicationStatus.New => "Новая",
        ApplicationStatus.Approved => "Одобрена",
        ApplicationStatus.Rejected => "Отклонена",
        ApplicationStatus.Pending => "На рассмотрении",
        _ => "Неизвестно"
    };

    public Color StatusColor => Status switch
    {
        ApplicationStatus.New => Color.FromArgb("#27AE60"),
        ApplicationStatus.Approved => Color.FromArgb("#3498DB"),
        ApplicationStatus.Rejected => Color.FromArgb("#95A5A6"),
        ApplicationStatus.Pending => Color.FromArgb("#F39C12"),
        _ => Color.FromArgb("#95A5A6")
    };
}