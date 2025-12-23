using ApiModels.Controllers.Projects.Responses;
using Domain.Enums;

namespace AlphaProjectManagerMobileApp.ViewModels.Projects;

public class ProjectItem
{
    public required Guid Id { get; set; }
    
    public required string Title { get; set; }
    
    public required string TeamTitle { get; set; }
    
    public required ProjectStatus Status { get; set; }
    
    public required Semester Semester { get; set; }
    
    public required int AcademicYear { get; set; }
    
    public string StatusText => Status.ToRuString();
    
    public string DateText => $"Год: {AcademicYear}, сем.: {Semester.ToRuString()}";
    
    public string TeamTitleText => $"Команда: \"{TeamTitle}\"";

    public static ProjectItem FromBriefResponse(ProjectBriefResponse p)
    {
        return new ProjectItem
        {
            Id = p.Id,
            Title = p.Title,
            TeamTitle = p.TeamTitle,
            Status = p.Status,
            Semester = p.Semester,
            AcademicYear = p.AcademicYear
        };
    }
}