using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Input;
using Avalonia;
using Avalonia.Media.Imaging;
using ReImagine.Obiekty;
using ReImAv.Models;
using ReImAv.Views;
using ReImAv.Views.Helper;

namespace ReImAv.ViewModels;

public partial class MainWindowVM : VMBase
{
    private Bitmap? _fractalImage;
    public ICommand OpenColorsWindowCommand { get; set; }
    public ICommand OpenEditorWindowCommand { get; set; }
    public GradientSettings gradient;
    public Bitmap? FractalImage { get => _fractalImage; set => SetProperty(ref _fractalImage, value); }
    public MainWindowVM()
    {
        gradient = new(new(100 / MathF.PI, 50 / MathF.PI, 0 / MathF.PI), new(30.72f, 10.24f, 51.2f), 230, 0);
        OpenColorsWindowCommand = new OpenWindow<Colors>(() => new Colors { DataContext = new ColorsVM(this) });
        OpenEditorWindowCommand = new OpenWindow<Editor>(() => new Editor { DataContext = new EditorVM() });
        Debug.WriteLine("debug main window here!!!");
    }
    internal override void UpdateImage()
    {
        FractalImage = CreateBitmap.MatrixToAvaloniaBitmap(Draw.MapaKolorówSIMD(Draw.CreateMatrix(ImageDims.Width, ImageDims.Height), gradient));
    }

    internal void UtwórzPola(Dictionary<string, ComplexNumber> zmienne)
    {
        throw new NotImplementedException();
    }

    internal ComplexNumber PrzekażWartośćPola(string nazwaZmiennej)
    {
        throw new NotImplementedException();
    }

    public string Greeting { get; } = "Welcome to ReImagine!";
}