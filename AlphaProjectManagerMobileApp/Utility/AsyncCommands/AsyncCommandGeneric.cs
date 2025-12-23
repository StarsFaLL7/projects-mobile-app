using System.Windows.Input;
using AlphaProjectManagerMobileApp.Utility.AsyncCommands.Interfaces;

namespace AlphaProjectManagerMobileApp.Utility.AsyncCommands;

public class AsyncCommand<T> : IAsyncCommand<T>
{
    private readonly Func<T, Task> _execute;
    private readonly Func<T, bool>? _canExecute;
    private bool _isExecuting;

    public event EventHandler? CanExecuteChanged;

    public AsyncCommand(
        Func<T, Task> execute,
        Func<T, bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public bool CanExecute(T parameter)
    {
        return !_isExecuting && (_canExecute?.Invoke(parameter) ?? true);
    }

    public async Task ExecuteAsync(T parameter)
    {
        if (!CanExecute(parameter))
            return;

        _isExecuting = true;
        RaiseCanExecuteChanged();

        try
        {
            await _execute(parameter);
        }
        finally
        {
            _isExecuting = false;
            RaiseCanExecuteChanged();
        }
    }

    public void RaiseCanExecuteChanged()
    {
        MainThread.BeginInvokeOnMainThread(() =>
            CanExecuteChanged?.Invoke(this, EventArgs.Empty));
    }

    #region ICommand Implementation

    bool ICommand.CanExecute(object? parameter)
    {
        return CanExecute(ConvertParameter(parameter));
    }

    void ICommand.Execute(object? parameter)
    {
        ExecuteAsync(ConvertParameter(parameter)).FireAndForgetSafeAsync();
    }

    private static T ConvertParameter(object? parameter)
    {
        if (parameter is null)
            return default!;

        if (parameter is T typedParam)
            return typedParam;

        // Поддержка конвертации типов (например, string -> int)
        try
        {
            return (T)Convert.ChangeType(parameter, typeof(T));
        }
        catch
        {
            return default!;
        }
    }

    #endregion
}