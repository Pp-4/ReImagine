using Microsoft.Win32;
using System.IO;
using System.Windows.Media.Imaging;

namespace ReImagine
{
    internal static class ImageExport
    {
        internal static void ExportPNG(BitmapSource obraz)
        {
            PngBitmapEncoder encoder = new();
            encoder.Frames.Add(BitmapFrame.Create(obraz));

            SaveFileDialog saveFileDialog = new()
            {
                InitialDirectory = "",
                Filter = "PNG Files (*.png)|*.png",
                Title = "Zapisz render jako"
            };
            if (saveFileDialog.ShowDialog() == true)
            {
                using FileStream fileStream = new(saveFileDialog.FileName, FileMode.Create);
                encoder.Save(fileStream);
            }
        }
    }
}