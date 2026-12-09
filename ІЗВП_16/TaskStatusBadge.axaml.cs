using Avalonia;
using Avalonia.Controls;

namespace TaskManager;

public partial class TaskStatusBadge : UserControl
{
    public static readonly StyledProperty<bool> IsCompletedProperty =
        AvaloniaProperty.Register<TaskStatusBadge, bool>(nameof(IsCompleted));

    public TaskStatusBadge() => InitializeComponent();

    public bool IsCompleted
    {
        get => GetValue(IsCompletedProperty);
        set => SetValue(IsCompletedProperty, value);
    }
}
