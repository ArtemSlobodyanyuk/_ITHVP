using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace TaskManager;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<TaskItem> _tasks = new();
    private readonly TaskStore _store;
    private bool _canSave = true;

    public MainWindow()
        : this(new TaskStore(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ІЗВП_16", "tasks.json")))
    {
    }

    internal MainWindow(TaskStore store)
    {
        _store = store;
        InitializeComponent();
        TaskList.ItemsSource = _tasks;
        TaskList.AddHandler(TaskItemControl.DeleteRequestedEvent, TaskItem_DeleteRequested);
        LoadTasks();
        UpdateCounter();
    }

    private void LoadTasks()
    {
        try
        {
            var tasks = _store.Load() ??
            [
                new TaskItem("Підготувати конспект"),
                new TaskItem("Зробити практичну")
            ];

            foreach (var task in tasks)
                AppendTask(task);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            _canSave = false;
            StorageStatusText.Text = "Не вдалося прочитати збережені завдання. Збереження вимкнено для цього сеансу.";
        }
    }

    private void SaveTasks()
    {
        if (!_canSave) return;

        try
        {
            _store.Save(_tasks);
            StorageStatusText.Text = string.Empty;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            StorageStatusText.Text = "Не вдалося зберегти завдання. Наступна зміна повторить спробу.";
        }
    }

    private void Add_Click(object? sender, RoutedEventArgs e) => AddTask();

    private void TaskInput_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        AddTask();
        e.Handled = true;
    }

    private void AddTask()
    {
        string title = TaskInput.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title))
        {
            StatusText.Text = "Введіть назву завдання.";
            TaskInput.Focus();
            return;
        }

        AppendTask(new TaskItem(title));
        TaskInput.Text = string.Empty;
        StatusText.Text = string.Empty;
        UpdateCounter();
        SaveTasks();
        TaskInput.Focus();
    }

    private void AppendTask(TaskItem task)
    {
        task.PropertyChanged += Task_PropertyChanged;
        _tasks.Add(task);
    }

    private void TaskItem_DeleteRequested(object? sender, RoutedEventArgs e)
    {
        if (e.Source is not TaskItemControl { DataContext: TaskItem task }) return;
        task.PropertyChanged -= Task_PropertyChanged;
        _tasks.Remove(task);
        StatusText.Text = string.Empty;
        UpdateCounter();
        SaveTasks();
        e.Handled = true;
    }

    private void Task_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(TaskItem.IsCompleted)) return;

        UpdateCounter();
        SaveTasks();
    }

    private void UpdateCounter()
    {
        int remaining = _tasks.Count(task => !task.IsCompleted);
        CounterText.Text = $"Невиконаних завдань: {remaining} із {_tasks.Count}";
    }
}
