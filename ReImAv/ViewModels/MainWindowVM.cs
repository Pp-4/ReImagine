using System.Diagnostics;
using System.Windows.Input;
using ReImAv.Views;

namespace ReImAv.ViewModels;

public partial class MainWindowVM : VMBase
{
    public ICommand OpenColorsWindowCommand { get; set; }
    public ICommand OpenEditorWindowCommand { get; set; }
    public MainWindowVM()
    {
        OpenColorsWindowCommand = new OpenWindow<Colors>();
        OpenEditorWindowCommand = new OpenWindow<Editor>();
        Debug.WriteLine("debug main window here!!!");
    }
    public string Greeting { get; } = "Welcome to ReImagine!";
    }