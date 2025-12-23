using ApiModels.Controllers.Tutors.Responses;

namespace AlphaProjectManagerMobileApp.Models;

public class TutorModel
{
    public required Guid Id { get; set; }
    
    public required string FirstName { get; set; }

    public string? LastName { get; set; } = "";
    
    public string? Patronymic { get; set; } = "";
    
    public required string FullName { get; set; }
    
    public static TutorModel FromApiResponse(TutorResponse tutor)
    {
        return new TutorModel
        {
            Id = tutor.Id,
            FullName = tutor.FullName,
            FirstName = tutor.FirstName,
            LastName = tutor.LastName,
            Patronymic = tutor.Patronymic
        };
    }
}