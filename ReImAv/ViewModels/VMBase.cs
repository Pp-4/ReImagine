using System;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ReImAv.ViewModels;

public class VMBase : ObservableObject
{
    public class OpenWindow<T>() : ICommand where T : Window, new()
    {
        T? window;
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter)
        {
            if (window is null || !window.IsLoaded)
            {
                window = new();
                window.Show();
            }
            else window.Activate();
        }
    }
    public static Bitmap MatrixToAvaloniaBitmap(uint[,] pixels)// convert argb int array to bitmap ; i didnt wrote this , best to not touch
    {
        int resX = pixels.GetUpperBound(0) + 1;
        int resY = pixels.GetUpperBound(1) + 1;

        //WriteableBitmap writableImg = new(resX, resY, 96, 96, PixelFormats.Bgr32, null); -- wersja windowsowa
        WriteableBitmap writableImg = new(new Avalonia.PixelSize(resX, resY), new Avalonia.Vector(96, 96), Avalonia.Platform.PixelFormat.Bgra8888);
        //lock the buffer
        var test = writableImg.Lock();
        
                for (int i = 0; i < resX; i++)
                {
                    for (int j = 0; j < resY; j++)
                    {
                        IntPtr backbuffer = test.Address;
                        //the buffer is a monodimensionnal array...
                        //backbuffer += j * writableImg.BackBufferStride; -- wersja windowsowa
                        backbuffer += j * test.RowBytes;
                        backbuffer += i * 4;
                        System.Runtime.InteropServices.Marshal.WriteInt32(backbuffer, (int)pixels[i, j]);
                    }
                }
        return writableImg;
    }
}
