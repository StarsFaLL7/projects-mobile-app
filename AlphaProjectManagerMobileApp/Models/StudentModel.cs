using ApiModels.Controllers.StudentRoles.Responses;
using ApiModels.Controllers.Students.Responses;

namespace AlphaProjectManagerMobileApp.Models;

public class StudentModel
{
    public required Guid Id { get; set; }
    
    public required string FirstName { get; set; }
    
    public required string LastName { get; set; }
    
    public string? Patronymic { get; set; } = "";

    public string FullName => string.IsNullOrWhiteSpace(Patronymic) ? $"{LastName} {FirstName}": $"{LastName} {FirstName} {Patronymic}";
    
    public string? AcademicGroup { get; set; } = "";

    public string DisplayInfoText => Role == null ? $"{AcademicGroup}" : $"{AcademicGroup}, {Role.Title}";
    
    public StudentRoleModel? Role { get; set; }
    
    public static StudentModel FromApiResponse(StudentResponse student)
    {
        return new StudentModel
        {
            FirstName = student.FirstName,
            LastName = student.LastName,
            Patronymic = student.Patronymic,
            AcademicGroup = student.AcademicGroup,
            Role = student.Role == null
                ? null
                : StudentRoleModel.FromApiResponse(student.Role),
            Id = student.Id
        };
    }
}