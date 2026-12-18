using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToDoList.Core.Models;

namespace ToDoList.UI.ViewModels;

public class CategoryViewModel : ObservableObject
{
    private readonly Func<CategoryViewModel, Task> _delete;
    public int Id { get; }
    public string Name { get; }
    public string Color { get; }
    public IAsyncRelayCommand DeleteCommand { get; }

    public CategoryViewModel(Category category, Func<CategoryViewModel, Task> delete)
    {
        Id = category.Id;
        Name = category.Name;
        Color = category.Color;
        _delete = delete;
        DeleteCommand = new AsyncRelayCommand(async () => await _delete(this));
    }

    public override string ToString() => Name;
}
