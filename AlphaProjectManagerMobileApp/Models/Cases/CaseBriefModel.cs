using ApiModels.Controllers.ProjectCases.Responses;

namespace AlphaProjectManagerMobileApp.Models.Cases;

public class CaseBriefModel
{
    public Guid Id { get; set; }
    
    public string Title { get; set; }

    public static CaseBriefModel FromApiResponse(ProjectCaseBriefResponse response)
    {
        return new CaseBriefModel
        {
            Id = response.Id,
            Title = response.Title
        };
    }
}