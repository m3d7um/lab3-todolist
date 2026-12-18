using ToDoList.Core.Models;

namespace ToDoList.Core.Services;

public interface ITaskService
{
    Task<List<TaskItem>> GetAllAsync();
    Task<List<Category>> GetCategoriesAsync();
    Task<TaskItem> AddAsync(string title, int? categoryId = null, int? parentId = null);
    Task ToggleAsync(int id);
    Task DeleteAsync(int id);
    Task<Category> AddCategoryAsync(string name, string color);
    Task DeleteCategoryAsync(int id);
}
