using System;
using System.Windows.Input;
using ReImAv.Views;

namespace ReImAv.ViewModels;

public partial class MainWindowVM : VMBase
{
    private readonly Colors colors;
    private readonly Editor editor;
    public ICommand OpenColorsWindowCommand { get; set; }
    public ICommand OpenEditorWindowCommand { get; set; }
    public MainWindowVM()
    {
        colors = new();
        editor = new();
        OpenColorsWindowCommand = new OpenColorsWindow(colors);
        OpenEditorWindowCommand = new OpenEditorWindow(editor);
    }
    public string Greeting { get; } = "Welcome to ReImagine!";
}
public class OpenColorsWindow(Colors window) : ICommand
{
    private Colors window = window;
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter)
    {
        if (window is not null)
        {
            if (!window.IsLoaded)
            {
                window = new();
                window.Show();
            }
            else window.Activate();
        }
    }
}
public class OpenEditorWindow(Editor window) : ICommand
{
    private Editor window = window;
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter)
    {
        if (window is not null)
        {
            if (!window.IsLoaded)
            {
                window = new();
                window.Show();
            }
            else window.Activate();
        }
    }
}