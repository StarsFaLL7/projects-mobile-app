using ApiModels.Controllers.ControlPoints.Responses;

namespace AlphaProjectManagerMobileApp.ViewModels.Home;

public class ControlPointItemView
{
    public required Guid Id { get; set; }
    
    public string? Title { get; set; }
    
    public DateOnly Date { get; set; }

    public string DateText => Date.ToString("dd.MM.yyyy");

    public static ControlPointItemView FromApiResponse(ControlPointResponse response)
    {
        return new ControlPointItemView
        {
            Id = response.Id,
            Title = response.Title,
            Date = response.Date
        };
    }
}