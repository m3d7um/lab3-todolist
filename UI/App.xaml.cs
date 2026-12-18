using Microsoft.Maui;
using Microsoft.Maui.Controls;
using ToDoList.Core.Services;
using ToDoList.UI.ViewModels;

namespace ToDoList.UI;

public partial class App : Application
{
    private readonly Page _rootPage;

    public App(ITaskService taskService)
    {
        InitializeComponent();
        _rootPage = new MainPage(new MainViewModel(taskService));
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(_rootPage);
    }
}
