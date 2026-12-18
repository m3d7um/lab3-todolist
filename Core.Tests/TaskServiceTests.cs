using Microsoft.EntityFrameworkCore;
using ToDoList.Core.Services;
using Xunit;

namespace ToDoList.Core.Tests;

public class TaskServiceTests : IDisposable
{
    private readonly TestDbContextFactory _factory;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _factory = new TestDbContextFactory();
        using var db = _factory.CreateDbContext();
        db.Database.EnsureCreated();
        _service = new TaskService(_factory);
    }

    [Fact]
    public async Task AddAsync_SavesTask()
    {
        var result = await _service.AddAsync("Купить молоко");
        Assert.True(result.Id > 0);
        Assert.Equal("Купить молоко", result.Title);
        Assert.False(result.IsCompleted);
    }

    [Fact]
    public async Task AddAsync_EmptyTitle_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.AddAsync("  "));
    }

    [Fact]
    public async Task ToggleAsync_ChangesCompletion()
    {
        var task = await _service.AddAsync("Проверить задачу");
        await _service.ToggleAsync(task.Id);
        var saved = (await _service.GetAllAsync()).Single();
        Assert.True(saved.IsCompleted);
    }

    [Fact]
    public async Task DeleteAsync_RemovesTask()
    {
        var task = await _service.AddAsync("Удалить меня");
        await _service.DeleteAsync(task.Id);
        Assert.Empty(await _service.GetAllAsync());
    }

    [Fact]
    public async Task DeleteParent_AlsoDeletesSubtasks()
    {
        var parent = await _service.AddAsync("Покупки");
        await _service.AddAsync("Хлеб", parentId: parent.Id);
        await _service.AddAsync("Молоко", parentId: parent.Id);
        await _service.DeleteAsync(parent.Id);
        Assert.Empty(await _service.GetAllAsync());
    }

    [Fact]
    public async Task AddCategory_AndAssignToTask()
    {
        var category = await _service.AddCategoryAsync("Покупки", "#16A34A");
        var task = await _service.AddAsync("Купить хлеб", category.Id);
        var saved = (await _service.GetAllAsync()).Single();
        Assert.Equal(category.Id, saved.CategoryId);
    }

    [Fact]
    public async Task InvalidCategoryColor_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.AddCategoryAsync("Работа", "red"));
    }

    [Fact]
    public async Task DeleteCategory_KeepsTasksWithoutCategory()
    {
        var category = await _service.AddCategoryAsync("Работа", "#2563EB");
        var task = await _service.AddAsync("Отчёт", category.Id);
        await _service.DeleteCategoryAsync(category.Id);
        var saved = await _service.GetAllAsync();
        Assert.Single(saved);
        Assert.Null(saved[0].CategoryId);
    }

    public void Dispose() => _factory.Dispose();
}
