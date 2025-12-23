using ApiModels.Controllers.Projects.Meetings.Responses;

namespace AlphaProjectManagerMobileApp.Models.Meeting;

public class MeetingBriefModel
{
    public required Guid Id { get; set; }
    
    public required string TeamTitle { get; set; }

    public int? ResultMark { get; set; }

    public string TeamTitleText => $"Команда \"{TeamTitle}\"";
    
    public required DateTime DateTime { get; set; }
    
    public bool IsFinished { get; set; }
    
    public int TotalTasks { get; set; }
    
    public int CompletedTasks { get; set; }
    
    public string DateTimeText => DateTime.ToString("dd.MM.yyyy") + " в " + DateTime.ToString("HH:mm");

    public static MeetingBriefModel FromApiResponse(MeetingBriefResponse response)
    {
        return new MeetingBriefModel
        {
            Id = response.Id,
            TeamTitle = response.TeamTitle ?? "Не указано",
            DateTime = response.DateTime,
            IsFinished = response.IsFinished,
            TotalTasks = response.TotalTasks,
            CompletedTasks = response.CompletedTasks,
            ResultMark = response.ResultMark
        };
    }
}