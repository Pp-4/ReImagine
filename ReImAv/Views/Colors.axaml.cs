using Avalonia.Controls;
using ReImAv.ViewModels;
namespace ReImAv.Views;
/// <summary>
/// colors window lets user pick gradient, that will be used for coloring fractal image
/// </summary>
public partial class Colors : Window
{
    public Colors() => InitializeComponent();
    private void OnSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (DataContext is ColorsVM vm)
        {
            if (sender is StackPanel imageContainer)
            {
                int width = (int)imageContainer.Bounds.Width;
                int height = (int)imageContainer.Bounds.Height;
                if (width < 1 || height < 1) throw new System.Exception("wrong bitmap size!");
                vm.ImageDims = new Avalonia.PixelSize(width, height);
            }
        }
    }
}