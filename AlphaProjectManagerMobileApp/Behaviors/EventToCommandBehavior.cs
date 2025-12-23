using System.Windows.Input;

namespace AlphaProjectManagerMobileApp.Behaviors;

public class EventToCommandBehavior : Behavior<VisualElement>
{
    public static readonly BindableProperty EventNameProperty =
        BindableProperty.Create(nameof(EventName), typeof(string), typeof(EventToCommandBehavior));

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(EventToCommandBehavior));

    public string EventName
    {
        get => (string)GetValue(EventNameProperty);
        set => SetValue(EventNameProperty, value);
    }

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    private Delegate? _eventHandler;

    protected override void OnAttachedTo(VisualElement bindable)
    {
        base.OnAttachedTo(bindable);
        RegisterEvent(bindable);
    }

    protected override void OnDetachingFrom(VisualElement bindable)
    {
        UnregisterEvent(bindable);
        base.OnDetachingFrom(bindable);
    }

    private void RegisterEvent(VisualElement bindable)
    {
        if (string.IsNullOrWhiteSpace(EventName))
            return;

        var eventInfo = bindable.GetType().GetEvent(EventName);
        if (eventInfo == null)
            return;

        var methodInfo = typeof(EventToCommandBehavior).GetMethod(nameof(OnEvent), 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        _eventHandler = Delegate.CreateDelegate(eventInfo.EventHandlerType!, this, methodInfo!);
        eventInfo.AddEventHandler(bindable, _eventHandler);
    }

    private void UnregisterEvent(VisualElement bindable)
    {
        if (string.IsNullOrWhiteSpace(EventName) || _eventHandler == null)
            return;

        var eventInfo = bindable.GetType().GetEvent(EventName);
        eventInfo?.RemoveEventHandler(bindable, _eventHandler);
        _eventHandler = null;
    }

    private void OnEvent(object? sender, EventArgs e)
    {
        if (Command?.CanExecute(null) == true)
            Command.Execute(null);
    }
}