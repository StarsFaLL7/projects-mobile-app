using ApiModels.Controllers.Base.Responses;

namespace ApiModels.Controllers.Authorization.Responses;

public class RegisterResponse : BaseStatusResponse
{
    public Guid? UserId { get; set; }
    
    public required string AccessToken { get; set; }
}