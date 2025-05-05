using System.Diagnostics;
using Avalonia.Media.Imaging;
using ReImAv.Models;
using ReImAv.Views.Helper;
namespace ReImAv.ViewModels;

public partial class ColorsVM : VMBase
{
    private Bitmap? _gradientPreviewImage;
    public Wrappers.GradientSettingsVM GradientParameters { get; }
    public Bitmap? GradientPreviewImage { get => _gradientPreviewImage; set => SetProperty(ref _gradientPreviewImage, value); }

    internal override void UpdateImage()
    {
        GradientPreviewImage = CreateBitmap.MatrixToAvaloniaBitmap(Draw.MapaKolorówSIMD(Draw.CreateMatrix(ImageDims.Width, ImageDims.Height), GradientParameters.Settings));
    }

    public ColorsVM(MainWindowVM parent) : base(parent)
    {
        GradientParameters = new(parent.gradient);
        GradientParameters.PropertyChanged += (s, e) => UpdateImage();
        Debug.WriteLine("and debug colors window here!!!");
    }
    public void SendSettingsToMain()
    {
        if (_parent is MainWindowVM mainWindow)
        {
            mainWindow.gradient = GradientParameters.Settings;
            mainWindow.UpdateImage();
        }
    }
}