using ApiModels.Controllers.Meetings.Responses;

namespace AlphaProjectManagerMobileApp.Models.Meeting;

public class AttendanceInfoModel
{
    public required Guid PersonId { get; set; }
    
    public required string FullName { get; set; }
    
    public required bool Attended { get; set; }
    
    public static AttendanceInfoModel FromApiResponse(AttendanceInfoResponse attendance)
    {
        return new AttendanceInfoModel
        {
            PersonId = attendance.PersonId,
            FullName = attendance.FullName,
            Attended = attendance.Attended
        };
    }
}