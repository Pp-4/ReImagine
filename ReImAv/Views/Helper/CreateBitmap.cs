using System;
using Avalonia;
using Avalonia.Media.Imaging;

namespace ReImAv.Views.Helper;
/// <summary>
/// Drawing related functions that seat here, and not in models because they use avalonia
/// </summary>
public static class CreateBitmap
{
    public static Bitmap MatrixToAvaloniaBitmap(uint[,] pixels)// convert argb int array to bitmap
    {
        int resX = pixels.GetUpperBound(0) + 1;
        int resY = pixels.GetUpperBound(1) + 1;

        //WriteableBitmap writableImg = new(resX, resY, 96, 96, PixelFormats.Bgr32, null); -- wpf version
        WriteableBitmap writableImg = new(new PixelSize(resX, resY), new Vector(96, 96), Avalonia.Platform.PixelFormat.Bgra8888);
        //lock the buffer
        var test = writableImg.Lock();

        for (int i = 0; i < resX; i++)
        {
            for (int j = 0; j < resY; j++)
            {
                IntPtr backbuffer = test.Address;
                //the buffer is a monodimensionnal array...
                //backbuffer += j * writableImg.BackBufferStride; -- wpf version
                backbuffer += j * test.RowBytes;
                backbuffer += i * 4;
                System.Runtime.InteropServices.Marshal.WriteInt32(backbuffer, (int)pixels[i, j]);
            }
        }
        test.Dispose();
        return writableImg;
    }
}