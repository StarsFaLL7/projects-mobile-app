namespace AlphaProjectManagerMobileApp.ViewModels.Students;

public class StudentItem
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Patronymic { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;

    public string FullName => $"{LastName} {FirstName} {Patronymic}";
}