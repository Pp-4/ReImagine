using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using ReImAv.ViewModels;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;
namespace ReImAv.Views;
/// <summary>
/// colors window lets user pick gradient, that will be used for coloring fractal image
/// </summary>
public partial class Colors : Window
{
    public Colors()
    {
        InitializeComponent();
        DataContext = new ColorsVM();
        SaveBitmap(ColorsVM.GetGradientPreview(10, 10),"test.png");
    }
        private void OnResized(object? sender, SizeChangedEventArgs e)
    {
        if (sender is Image image && image.IsLoaded)
        {
            if(image.Width < 1 || image.Height < 1) throw new Exception("wrong size!");
            Bitmap bitmap = ColorsVM.GetGradientPreview((int)image.Width, (int)image.Height);
            image.Source = bitmap;
            Debug.WriteLine("rozmiar zmieniony!");
        }
    }
    private static void SaveBitmap(Bitmap bitmap, string path)
{
        using FileStream fs = File.OpenWrite(path);
        bitmap.Save(fs);
    }
}