using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToDoList.Core.Models;

namespace ToDoList.UI.ViewModels;

public class TaskItemViewModel : ObservableObject
{
    private readonly Func<TaskItemViewModel, Task> _toggle;
    private readonly Func<TaskItemViewModel, Task> _delete;
    private readonly Func<TaskItemViewModel, string, Task<bool>> _addSubtask;
    private bool _isCompleted;
    private string _newSubtaskTitle = string.Empty;

    public int Id { get; }
    public int? CategoryId { get; }
    public string Title { get; }
    public string CategoryName { get; }
    public string CategoryColor { get; }
    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            if (SetProperty(ref _isCompleted, value))
                OnPropertyChanged(nameof(CompletionMark));
        }
    }
    public string CompletionMark => IsCompleted ? "✓" : "○";
    public ObservableCollection<TaskItemViewModel> Children { get; } = new();
    public string NewSubtaskTitle
    {
        get => _newSubtaskTitle;
        set => SetProperty(ref _newSubtaskTitle, value);
    }

    public IAsyncRelayCommand ToggleCommand { get; }
    public IAsyncRelayCommand DeleteCommand { get; }
    public IAsyncRelayCommand AddSubtaskCommand { get; }

    public TaskItemViewModel(TaskItem task,
        Func<TaskItemViewModel, Task> toggle,
        Func<TaskItemViewModel, Task> delete,
        Func<TaskItemViewModel, string, Task<bool>> addSubtask)
    {
        Id = task.Id;
        CategoryId = task.CategoryId;
        Title = task.Title;
        IsCompleted = task.IsCompleted;
        CategoryName = task.Category?.Name ?? "Без категории";
        CategoryColor = task.Category?.Color ?? "#CBD5E1";
        _toggle = toggle;
        _delete = delete;
        _addSubtask = addSubtask;
        ToggleCommand = new AsyncRelayCommand(async () => await _toggle(this));
        DeleteCommand = new AsyncRelayCommand(async () => await _delete(this));
        AddSubtaskCommand = new AsyncRelayCommand(AddSubtaskAsync);
    }

    private async Task AddSubtaskAsync()
    {
        if (string.IsNullOrWhiteSpace(NewSubtaskTitle)) return;
        var title = NewSubtaskTitle.Trim();
        var added = await _addSubtask(this, title);
        if (added)
            NewSubtaskTitle = string.Empty;
    }
}
