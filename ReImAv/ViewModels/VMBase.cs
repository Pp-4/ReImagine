using System;
using System.Windows.Input;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;

using CommunityToolkit.Mvvm.ComponentModel;

namespace ReImAv.ViewModels;

public class VMBase() : ObservableObject
{
    internal VMBase? _parent;
    public VMBase(VMBase parent) : this()
    {
        _parent = parent;
    }
    public class OpenWindow<T>(Func<T> windowFactory) : ICommand where T : Window, new()
    {
        private T? window;
        private readonly Func<T> _windowFactory = windowFactory;
        public event EventHandler? CanExecuteChanged;//what to do with you ? hmmm...

        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter)
        {
            if (window is null || !window.IsLoaded)
            {
                RaiseCanExecuteChanged();
                window = _windowFactory();
                window.Show();
            }
            else window.Activate();
        }
        private void RaiseCanExecuteChanged()// not used for anything atm
        {
            this.CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public static Bitmap MatrixToAvaloniaBitmap(uint[,] pixels)// convert argb int array to bitmap
    {
        int resX = pixels.GetUpperBound(0) + 1;
        int resY = pixels.GetUpperBound(1) + 1;

        //WriteableBitmap writableImg = new(resX, resY, 96, 96, PixelFormats.Bgr32, null); -- wersja windowsowa
        WriteableBitmap writableImg = new(new PixelSize(resX, resY), new Vector(96, 96), Avalonia.Platform.PixelFormat.Bgra8888);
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
        test.Dispose();
        return writableImg;
    }
}