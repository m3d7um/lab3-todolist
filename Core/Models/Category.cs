namespace ToDoList.Core.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#64748B";
    public List<TaskItem> Tasks { get; set; } = new();
}
