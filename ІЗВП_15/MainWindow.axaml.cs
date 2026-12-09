using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace TaskManager;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<TaskItem> _tasks = new();

    public MainWindow()
    {
        InitializeComponent();
        TaskList.ItemsSource = _tasks;
        UpdateCounter();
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

        var task = new TaskItem(title);
        task.PropertyChanged += Task_PropertyChanged;
        _tasks.Add(task);
        TaskInput.Text = string.Empty;
        StatusText.Text = string.Empty;
        UpdateCounter();
        TaskInput.Focus();
    }

    private void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if (TaskList.SelectedItem is not TaskItem task) return;
        task.PropertyChanged -= Task_PropertyChanged;
        _tasks.Remove(task);
        StatusText.Text = string.Empty;
        UpdateCounter();
    }

    private void TaskList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        DeleteButton.IsEnabled = TaskList.SelectedItem is TaskItem;
    }

    private void Task_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TaskItem.IsCompleted))
            UpdateCounter();
    }

    private void UpdateCounter()
    {
        int remaining = _tasks.Count(task => !task.IsCompleted);
        CounterText.Text = $"Невиконаних завдань: {remaining} із {_tasks.Count}";
    }
}
