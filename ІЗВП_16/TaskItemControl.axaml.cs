using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TaskManager;

public partial class TaskItemControl : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<TaskItemControl, string>(nameof(Title), string.Empty);

    public static readonly StyledProperty<bool> IsCompletedProperty =
        AvaloniaProperty.Register<TaskItemControl, bool>(nameof(IsCompleted));

    public static readonly RoutedEvent<RoutedEventArgs> DeleteRequestedEvent =
        RoutedEvent.Register<TaskItemControl, RoutedEventArgs>(nameof(DeleteRequested), RoutingStrategies.Bubble);

    public TaskItemControl() => InitializeComponent();

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public bool IsCompleted
    {
        get => GetValue(IsCompletedProperty);
        set => SetValue(IsCompletedProperty, value);
    }

    public event EventHandler<RoutedEventArgs> DeleteRequested
    {
        add => AddHandler(DeleteRequestedEvent, value);
        remove => RemoveHandler(DeleteRequestedEvent, value);
    }

    private void Delete_Click(object? sender, RoutedEventArgs e) =>
        RaiseEvent(new RoutedEventArgs(DeleteRequestedEvent));
}
