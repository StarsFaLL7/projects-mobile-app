namespace AlphaProjectManagerMobileApp.Utility.AsyncCommands;

public static class TaskExtensions
{
    public static async void FireAndForgetSafeAsync(
        this Task task,
        Action<Exception>? onException = null)
    {
        try
        {
            await task;
        }
        catch (Exception ex)
        {
            onException?.Invoke(ex);
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"AsyncCommand Error: {ex}");
#endif
        }
    }
}