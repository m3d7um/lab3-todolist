using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToDoList.Core.Models;
using ToDoList.Core.Services;

namespace ToDoList.UI.ViewModels;

public class MainViewModel : ObservableObject
{
    private readonly ITaskService _service;
    private string _newTitle = string.Empty;
    private string _newCategoryName = string.Empty;
    private string _newCategoryColor = "#4F46E5";
    private CategoryViewModel? _selectedCategory;
    private string _statusMessage = string.Empty;
    private bool _showCompleted;
    public bool CanAddTask => !string.IsNullOrWhiteSpace(NewTitle);
    public ObservableCollection<TaskItemViewModel> Tasks { get; } = new();
    public ObservableCollection<TaskItemViewModel> VisibleTasks { get; } = new();
    public ObservableCollection<CategoryViewModel> Categories { get; } = new();
    public ObservableCollection<CategoryViewModel> CategoryChoices { get; } = new();

    public string NewTitle { get => _newTitle;
        set
        {
            if (SetProperty(ref _newTitle, value))
                AddTaskCommand.NotifyCanExecuteChanged();
        }
    }
    public string NewCategoryName { get => _newCategoryName; set => SetProperty(ref _newCategoryName, value); }
    public string NewCategoryColor { get => _newCategoryColor; set => SetProperty(ref _newCategoryColor, value); }
    public CategoryViewModel? SelectedCategory { get => _selectedCategory; set => SetProperty(ref _selectedCategory, value); }
    public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
    public bool ShowCompleted
    {
        get => _showCompleted;
        set
        {
            if (SetProperty(ref _showCompleted, value))
                RefreshVisibleTasks();
        }
    }
    public int TotalCount => CountAll(Tasks);
    public int CompletedCount => CountCompleted(Tasks);
    public string ProgressText => $"Выполнено {CompletedCount} из {TotalCount}";

    public IAsyncRelayCommand AddTaskCommand { get; }
    public IAsyncRelayCommand AddCategoryCommand { get; }
    public IRelayCommand ShowAllCommand { get; }
    public IRelayCommand ShowActiveCommand { get; }

    public MainViewModel(ITaskService service)
    {
        _service = service;
        AddTaskCommand = new AsyncRelayCommand(AddTaskAsync, () => !string.IsNullOrWhiteSpace(NewTitle));
        AddCategoryCommand = new AsyncRelayCommand(AddCategoryAsync);
        ShowAllCommand = new RelayCommand(() => ShowCompleted = true);
        ShowActiveCommand = new RelayCommand(() => ShowCompleted = false);
    }

    public async Task LoadAsync()
    {
        try
        {
            var tasks = await _service.GetAllAsync();
            var categories = await _service.GetCategoriesAsync();
            SelectedCategory = null;
            Tasks.Clear();
            Categories.Clear();
            CategoryChoices.Clear();

            foreach (var category in categories)
            {
                var vm = new CategoryViewModel(category, DeleteCategoryAsync);
                Categories.Add(vm);
                CategoryChoices.Add(vm);
            }

            var map = new Dictionary<int, TaskItemViewModel>();
            foreach (var task in tasks)
                map[task.Id] = CreateTaskViewModel(task);

            foreach (var task in tasks)
            {
                var vm = map[task.Id];
                if (task.ParentId.HasValue && map.TryGetValue(task.ParentId.Value, out var parent))
                    parent.Children.Add(vm);
                else
                    Tasks.Add(vm);
            }

            RefreshVisibleTasks();
            UpdateCounters();
            StatusMessage = string.Empty;
        }
        catch (Exception ex)
        {
            StatusMessage = "Не удалось загрузить список: " + ex.Message;
        }
    }

    private TaskItemViewModel CreateTaskViewModel(TaskItem task)
        => new(task, ToggleTaskAsync, DeleteTaskAsync, AddSubtaskAsync);

    private async Task AddTaskAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            StatusMessage = "Сначала введи название задачи.";
            return;
        }

        try
        {
            var saved = await _service.AddAsync(NewTitle, SelectedCategory?.Id);
            var fullTask = (await _service.GetAllAsync()).First(t => t.Id == saved.Id);
            Tasks.Add(CreateTaskViewModel(fullTask));
            NewTitle = string.Empty;
            StatusMessage = string.Empty;
            RefreshVisibleTasks();
            UpdateCounters();
        }
        catch (Exception ex) { StatusMessage = ex.Message; }
    }

    private async Task<bool> AddSubtaskAsync(TaskItemViewModel parent, string title)
    {
        try
        {
            var saved = await _service.AddAsync(title, parent.CategoryId, parent.Id);
            var fullTask = (await _service.GetAllAsync()).First(t => t.Id == saved.Id);
            parent.Children.Add(CreateTaskViewModel(fullTask));
            StatusMessage = string.Empty;
            UpdateCounters();
            return true;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
            return false;
        }
    }

    private async Task ToggleTaskAsync(TaskItemViewModel task)
    {
        try
        {
            await _service.ToggleAsync(task.Id);
            task.IsCompleted = !task.IsCompleted;
            RefreshVisibleTasks();
            UpdateCounters();
        }
        catch (Exception ex) { StatusMessage = ex.Message; }
    }

    private async Task DeleteTaskAsync(TaskItemViewModel task)
    {
        try
        {
            await _service.DeleteAsync(task.Id);
            RemoveTask(Tasks, task);
            RefreshVisibleTasks();
            UpdateCounters();
        }
        catch (Exception ex) { StatusMessage = ex.Message; }
    }

    private static bool RemoveTask(ObservableCollection<TaskItemViewModel> list, TaskItemViewModel target)
    {
        if (list.Remove(target)) return true;
        foreach (var item in list)
            if (RemoveTask(item.Children, target)) return true;
        return false;
    }

    private async Task AddCategoryAsync()
    {
        try
        {
            var category = await _service.AddCategoryAsync(NewCategoryName, NewCategoryColor);
            var vm = new CategoryViewModel(category, DeleteCategoryAsync);
            Categories.Add(vm);
            CategoryChoices.Add(vm);
            SelectedCategory = vm;
            NewCategoryName = string.Empty;
            StatusMessage = string.Empty;
        }
        catch (Exception ex) { StatusMessage = ex.Message; }
    }

    private async Task DeleteCategoryAsync(CategoryViewModel category)
    {
        try
        {
            await _service.DeleteCategoryAsync(category.Id);
            Categories.Remove(category);
            CategoryChoices.Remove(category);
            if (SelectedCategory?.Id == category.Id) SelectedCategory = null;
            await LoadAsync();
        }
        catch (Exception ex) { StatusMessage = ex.Message; }
    }

    private void RefreshVisibleTasks()
    {
        VisibleTasks.Clear();
        foreach (var task in Tasks)
        {
            if (ShowCompleted || !task.IsCompleted)
                VisibleTasks.Add(task);
        }
    }

    private void UpdateCounters()
    {
        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(CompletedCount));
        OnPropertyChanged(nameof(ProgressText));
    }

    private static int CountAll(IEnumerable<TaskItemViewModel> tasks)
        => tasks.Sum(t => 1 + CountAll(t.Children));

    private static int CountCompleted(IEnumerable<TaskItemViewModel> tasks)
        => tasks.Sum(t => (t.IsCompleted ? 1 : 0) + CountCompleted(t.Children));
}
