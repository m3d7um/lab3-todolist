using Microsoft.EntityFrameworkCore;
using ToDoList.Core.Data;
using ToDoList.Core.Models;

namespace ToDoList.Core.Services;

public class TaskService : ITaskService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public TaskService(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<List<TaskItem>> GetAllAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Tasks.Include(t => t.Category)
            .OrderBy(t => t.CreatedAt).ToListAsync();
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Categories.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<TaskItem> AddAsync(string title, int? categoryId = null, int? parentId = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Введите название задачи.", nameof(title));
        if (title.Trim().Length > 200)
            throw new ArgumentException("Название не должно быть длиннее 200 символов.", nameof(title));

        await using var db = await _factory.CreateDbContextAsync();
        if (categoryId.HasValue && !await db.Categories.AnyAsync(c => c.Id == categoryId.Value))
            throw new ArgumentException("Категория не найдена.", nameof(categoryId));
        if (parentId.HasValue && !await db.Tasks.AnyAsync(t => t.Id == parentId.Value))
            throw new ArgumentException("Родительская задача не найдена.", nameof(parentId));

        var task = new TaskItem
        {
            Title = title.Trim(), CategoryId = categoryId, ParentId = parentId,
            CreatedAt = DateTime.UtcNow
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        return task;
    }

    public async Task ToggleAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var task = await db.Tasks.FindAsync(id)
            ?? throw new ArgumentException("Задача не найдена.", nameof(id));
        task.IsCompleted = !task.IsCompleted;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var task = await db.Tasks.FindAsync(id)
            ?? throw new ArgumentException("Задача не найдена.", nameof(id));
        db.Tasks.Remove(task);
        await db.SaveChangesAsync();
    }

    public async Task<Category> AddCategoryAsync(string name, string color)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Введите название категории.", nameof(name));
        if (string.IsNullOrWhiteSpace(color) || !IsHexColor(color))
            throw new ArgumentException("Укажите цвет в формате #RRGGBB.", nameof(color));

        await using var db = await _factory.CreateDbContextAsync();
        var category = new Category { Name = name.Trim(), Color = color.Trim().ToUpperInvariant() };
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category;
    }

    public async Task DeleteCategoryAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var category = await db.Categories.FindAsync(id)
            ?? throw new ArgumentException("Категория не найдена.", nameof(id));
        db.Categories.Remove(category);
        await db.SaveChangesAsync();
    }

    private static bool IsHexColor(string color)
    {
        if (color.Length != 7 || color[0] != '#') return false;
        for (int i = 1; i < color.Length; i++)
        {
            char c = color[i];
            if (!((c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f')))
                return false;
        }
        return true;
    }
}
