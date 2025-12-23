using System.Windows.Input;
using AlphaProjectManagerMobileApp.Utility.AsyncCommands.Interfaces;

namespace AlphaProjectManagerMobileApp.Utility.AsyncCommands;

public class AsyncCommand : IAsyncCommand
{
    private readonly Func<Task> _execute;
    private readonly Func<bool>? _canExecute;
    private bool _isExecuting;

    public event EventHandler? CanExecuteChanged;

    public AsyncCommand(
        Func<Task> execute,
        Func<bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public bool CanExecute() => !_isExecuting && (_canExecute?.Invoke() ?? true);

    public async Task ExecuteAsync()
    {
        if (!CanExecute())
            return;

        _isExecuting = true;
        RaiseCanExecuteChanged();

        try
        {
            await _execute();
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

    bool ICommand.CanExecute(object? parameter) => CanExecute();
    void ICommand.Execute(object? parameter) => ExecuteAsync().FireAndForgetSafeAsync();
}