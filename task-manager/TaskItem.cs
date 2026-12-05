using System.ComponentModel;

namespace TaskManager;

public sealed class TaskItem : INotifyPropertyChanged
{
    public string Title { get; }
    private bool _isCompleted;

    public TaskItem(string title) => Title = title;

    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            if (_isCompleted == value) return;
            _isCompleted = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsCompleted)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
