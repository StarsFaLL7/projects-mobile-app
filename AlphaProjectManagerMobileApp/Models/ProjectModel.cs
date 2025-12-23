using AlphaProjectManagerMobileApp.Models.Meeting;
using ApiModels.Controllers.Projects.ControlPointsInProject.Responses;
using ApiModels.Controllers.Projects.Meetings.Responses;
using ApiModels.Controllers.Projects.Responses;
using ApiModels.Controllers.Students.Responses;
using ApiModels.Controllers.Tutors.Responses;
using Domain.Enums;

namespace AlphaProjectManagerMobileApp.Models;

public class ProjectModel
{
    public required Guid Id { get; set; }
    
    public Guid? CaseId { get; set; }
    
    public string? CaseTitle { get; set; }
    
    public required string Title { get; set; }
    
    public required string Description { get; set; }
    
    public string? MeetingUrl { get; set; }
    
    public required string TeamTitle { get; set; }
    
    public required ProjectStatus Status { get; set; }
    
    public required Semester Semester { get; set; }
    
    public required int AcademicYear { get; set; }
    
    public TutorModel? Tutor { get; set; }
    
    public required List<ControlPointProjectModel> ControlPoints { get; set; }
    
    public required List<StudentModel> Students { get; set; }
    
    public required List<MeetingBriefModel> Meetings { get; set; }
    
    public static ProjectModel FromApiResponse(ProjectFullResponse response)
    {
        return new ProjectModel
        {
            Id = response.Id,
            CaseId = response.CaseId,
            CaseTitle = response.CaseTitle,
            Title = response.Title,
            Description = response.Description,
            MeetingUrl = response.MeetingUrl,
            TeamTitle = response.TeamTitle,
            Status = response.Status,
            Semester = response.Semester,
            AcademicYear = response.AcademicYear,
            Tutor = response.Tutor == null
                ? null
                : TutorModel.FromApiResponse(response.Tutor),
            ControlPoints = response.ControlPoints.Select(ControlPointProjectModel.FromApiResponse)
                .ToList(),
            Students = response.Students.Select(StudentModel.FromApiResponse)
                .ToList(),
            Meetings = response.Meetings.Select(MeetingBriefModel.FromApiResponse)
                .ToList()
        };
    }
}