using Microsoft.Maui.Controls;
using ToDoList.Core.Services;
using ToDoList.UI.ViewModels;

namespace ToDoList.UI;

public partial class App : Application
{
    public App(ITaskService taskService)
    {
        InitializeComponent();
        MainPage = new MainPage(new MainViewModel(taskService));
    }
}