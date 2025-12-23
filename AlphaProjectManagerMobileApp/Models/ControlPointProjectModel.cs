using ApiModels.Controllers.Projects.ControlPointsInProject.Responses;

namespace AlphaProjectManagerMobileApp.Models;

public class ControlPointProjectModel
{
    public Guid Id { get; set; }
    
    public Guid? ControlPointTemplateId { get; set; }
    
    public string? VideoUrl { get; set; }
    
    public string? Title { get; set; }
    
    public bool Completed { get; set; }
    
    public int CompanyMark { get; set; }
    
    public int UrfuMark { get; set; }
    
    public DateOnly Date { get; set; }

    public string DateText => Date.ToString("dd.MM.yyyy");
    
    public bool HasMarkInTeamPro { get; set; }
    
    public static ControlPointProjectModel FromApiResponse(ControlPointProjectResponse point)
    {
        return new ControlPointProjectModel
        {
            Id = point.Id,
            ControlPointTemplateId = point.ControlPointTemplateId,
            VideoUrl = point.VideoUrl,
            Title = point.Title,
            Completed = point.Completed,
            CompanyMark = point.CompanyMark,
            UrfuMark = point.UrfuMark,
            Date = point.Date,
            HasMarkInTeamPro = point.HasMarkInTeamPro
        };
    }
}