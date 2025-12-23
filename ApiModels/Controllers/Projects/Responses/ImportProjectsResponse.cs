using ApiModels.Controllers.Base.Responses;

namespace ApiModels.Controllers.Projects.Responses;

public class ImportProjectsResponse : BaseStatusResponse
{
    public required List<ProjectBriefResponse> CreatedProjects { get; set; }
    
    public required List<ProjectBriefResponse> UpdatedProjects { get; set; }
}