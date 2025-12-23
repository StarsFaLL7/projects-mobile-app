using ApiModels.Controllers.Projects.Meetings.Responses;

namespace ApiModels.Controllers.Meetings.Responses;

public class MeetingBriefListResponse
{
    public required List<MeetingBriefResponse> Meetings { get; set; }
}