namespace AlphaProjectManagerMobileApp.Models.Meeting;

public class MeetingFullModel
{
    public required Guid Id { get; set; }

    public required string Description { get; set; }

    public required int ResultMark { get; set; }

    public required bool IsFinished { get; set; }

    public required DateTime DateTime { get; set; }

    public required List<TodoTaskModel> TodoTasks { get; set; }
    
    public required List<AttendanceInfoModel> StudentAttendances { get; set; }
    
    public required List<AttendanceInfoModel> TutorAttendances { get; set; }
}