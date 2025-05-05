using System;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using ReImAv.ViewModels;
namespace ReImAv.Views;
/// <summary>
/// colors window lets user pick gradient, that will be used for coloring fractal image
/// </summary>
public partial class Colors : Window
{
    private ColorsVM VM => (ColorsVM)DataContext!;
    public Colors() => InitializeComponent();
    private void OnSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (sender is StackPanel imageContainer)
        {
            int width = (int)imageContainer.Bounds.Width;
            int height = (int)imageContainer.Bounds.Height;
            if (width < 1 || height < 1) throw new System.Exception("wrong bitmap size!");
            VM.ImageDims = new Avalonia.PixelSize(width, height);
        }
    }
    private void OnWindowClosed(object? sender, WindowClosingEventArgs e)
    {
        Debug.WriteLine("closing colors window");
        VM.GradientParameters.WindowClosed = true;
    }
    private void OnButtonClick(object? sender, RoutedEventArgs e) => VM.SendSettingsToMain();
}