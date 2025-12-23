namespace AlphaProjectManagerMobileApp.Controls.CheckpointPopup.Models;

public class CheckpointEditResult
{
    public bool IsSaved { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
}