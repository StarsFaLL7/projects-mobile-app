namespace Domain.Enums;

public enum ProjectStatus
{
    Created = 0,
    InWork = 1,
    Completed = 2
}

public static class ProjectStatusExtensions
{
    public static string ToRuString(this ProjectStatus status)
    {
        return status switch
        {
            ProjectStatus.Created => "Создан",
            ProjectStatus.InWork => "В работе",
            ProjectStatus.Completed => "Завершён",
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
        };
    }
}