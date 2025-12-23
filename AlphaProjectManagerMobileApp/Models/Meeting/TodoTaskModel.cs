using ApiModels.Controllers.Meetings.Responses;

namespace AlphaProjectManagerMobileApp.Models.Meeting;

public class TodoTaskModel
{
    public required Guid Id { get; set; }
    
    public required bool IsCompleted { get; set; }
    
    public required string Title { get; set; }

    public static TodoTaskModel FromTodoTask(TodoTaskResponse task)
    {
        return new TodoTaskModel
        {
            Id = task.Id,
            IsCompleted = task.IsCompleted,
            Title = task.Title
        };
    }
}