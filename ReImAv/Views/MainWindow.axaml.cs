using Avalonia.Controls;
using ReImAv.ViewModels;
namespace ReImAv.Views;

public partial class MainWindow : Window
{
    private MainWindowVM VM => (MainWindowVM)DataContext!;
    public MainWindow()
    {
        InitializeComponent();
    }
    private void OnSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (sender is StackPanel imageContainer)
        {
            int width = (int)imageContainer.Bounds.Width;
            int height = (int)imageContainer.Bounds.Height;
            if (width < 1 || height < 1) throw new System.Exception("Wrong fractal image size!");
            VM.ImageDims = new Avalonia.PixelSize(width, height);
        }
    }
}