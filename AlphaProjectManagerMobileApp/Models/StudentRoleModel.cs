using ApiModels.Controllers.StudentRoles.Responses;

namespace AlphaProjectManagerMobileApp.Models;

public class StudentRoleModel
{
    public required Guid Id { get; set; }
    
    public required string Title { get; set; }
    
    public static StudentRoleModel FromApiResponse(StudentRoleResponse role)
    {
        return new StudentRoleModel
        {
            Id = role.Id,
            Title = role.Title
        };
    }
}