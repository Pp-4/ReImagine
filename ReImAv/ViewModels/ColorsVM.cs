using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using ReImAv.Models;
using ReImAv.ViewModels.Wrappers;
using ReImAv.Views;
namespace ReImAv.ViewModels;

public partial class ColorsVM : VMBase
{
    private PixelSize _imgDims;
    private Bitmap? _gradientPreviewImage;
    public GradientSettingsVM GradientParameters { get; }
    public PixelSize ImageDims { get => _imgDims; set { if (SetProperty(ref _imgDims, value)) UpdatePreview(); } }
    public Bitmap? GradientPreviewImage { get => _gradientPreviewImage; set => SetProperty(ref _gradientPreviewImage, value); }
    
    private void UpdatePreview()
    {
        GradientPreviewImage = MatrixToAvaloniaBitmap(Draw.MapaKolorówSIMD(Draw.CreateMatrix(_imgDims.Width, _imgDims.Height), GradientParameters.Settings));
    }

    public ColorsVM(MainWindowVM parent): base(parent)
    {
        GradientParameters = new(parent.gradient);
        GradientParameters.PropertyChanged += (s, e) => UpdatePreview();
        Debug.WriteLine("and debug colors window here!!!");
    }
}