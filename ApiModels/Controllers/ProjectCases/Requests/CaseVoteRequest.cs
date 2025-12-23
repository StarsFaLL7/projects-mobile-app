using Domain.Enums;

namespace ApiModels.Controllers.ProjectCases.Requests;

public class CaseVoteRequest
{
    public CaseReactionType ReactionType { get; set; }
}