namespace AlphaProjectManagerMobileApp.Services;

public class ServiceActionObjectResult<T> : ServiceActionResult
{
    public T Result { get; set; }
}