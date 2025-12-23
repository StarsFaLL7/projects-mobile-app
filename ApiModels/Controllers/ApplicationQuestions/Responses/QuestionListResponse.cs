using ApiModels.Controllers.Base.Responses;

namespace ApiModels.Controllers.ApplicationQuestions.Responses;

public class QuestionListResponse : BaseStatusResponse
{
    public required QuestionResponse[] Questions { get; set; }
}