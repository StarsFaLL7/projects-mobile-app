using ApiModels.Controllers.Base.Responses;

namespace ApiModels.Controllers.ProjectCases.Responses;

public class ProjectCaseListResponse : BaseStatusResponse
{
    public required ProjectCaseBriefResponse[] Cases { get; set; }
}