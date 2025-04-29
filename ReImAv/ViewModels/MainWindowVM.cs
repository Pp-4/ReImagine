using System;
using System.Diagnostics;
using System.Windows.Input;
using ReImAv.Models;
using ReImAv.Views;

namespace ReImAv.ViewModels;

public partial class MainWindowVM : VMBase
{
    public ICommand OpenColorsWindowCommand { get; set; }
    public ICommand OpenEditorWindowCommand { get; set; }
    public GradientSettings gradient;
    public MainWindowVM()
    {
        gradient = new(new(100 / MathF.PI, 50 / MathF.PI, 0 / MathF.PI), new(30.72f, 10.24f, 51.2f), 230, 0);
        OpenColorsWindowCommand = new OpenWindow<Colors>(() => new Colors{DataContext = new ColorsVM(this)});
        OpenEditorWindowCommand = new OpenWindow<Editor>(() => new Editor{DataContext = new EditorVM()});
        Debug.WriteLine("debug main window here!!!");
    }
    public string Greeting { get; } = "Welcome to ReImagine!";
    }