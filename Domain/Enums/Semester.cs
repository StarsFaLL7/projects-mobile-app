namespace Domain.Enums;

public enum Semester
{
    Autumn = 0,
    Spring = 1
}

public static class SemesterExtensions
{
    public static string ToRuString(this Semester semester)
    {
        return semester switch
        {
            Semester.Autumn => "Осень",
            Semester.Spring => "Весна",
            _ => throw new ArgumentOutOfRangeException(nameof(semester), semester, null)
        };
    }
}