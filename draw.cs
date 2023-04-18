using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Math;
namespace ReImagine
{
    static class Draw//convert matrix to image
    {
        public static BitmapSource DrawImage(uint[,] pixels)// convert argb int array to bitmap ; i didnt wrote this , best to not touch
        {
            int resX = pixels.GetUpperBound(0) + 1;
            int resY = pixels.GetUpperBound(1) + 1;

            WriteableBitmap writableImg = new WriteableBitmap(resX, resY, 96, 96, PixelFormats.Bgr32, null);

            //lock the buffer
            writableImg.Lock();

            for (int i = 0; i < resX; i++)
            {
                for (int j = 0; j < resY; j++)
                {
                    IntPtr backbuffer = writableImg.BackBuffer;
                    //the buffer is a monodimensionnal array...
                    backbuffer += j * writableImg.BackBufferStride;
                    backbuffer += i * 4;
                    System.Runtime.InteropServices.Marshal.WriteInt32(backbuffer, (int)pixels[i, j]);
                }
            }

            //specify the area to update
            writableImg.AddDirtyRect(new Int32Rect(0, 0, resX, resY));
            //release the buffer and show the image
            writableImg.Unlock();

            return writableImg;
        }
        public static BitmapSource DrawImage(int[,] pixels)// convert argb int array to bitmap ; i didnt wrote this , best to not touch
        {
            int resX = pixels.GetUpperBound(0) + 1;
            int resY = pixels.GetUpperBound(1) + 1;

            WriteableBitmap writableImg = new WriteableBitmap(resX, resY, 96, 96, PixelFormats.Bgr32, null);

            //lock the buffer
            writableImg.Lock();

            for (int i = 0; i < resX; i++)
            {
                for (int j = 0; j < resY; j++)
                {
                    IntPtr backbuffer = writableImg.BackBuffer;
                    //the buffer is a monodimensionnal array...
                    backbuffer += j * writableImg.BackBufferStride;
                    backbuffer += i * 4;
                    System.Runtime.InteropServices.Marshal.WriteInt32(backbuffer, (int)pixels[i, j]);
                }
            }

            //specify the area to update
            writableImg.AddDirtyRect(new Int32Rect(0, 0, resX, resY));
            //release the buffer and show the image
            writableImg.Unlock();

            return writableImg;
        }

        public static uint[,] ColorMap(int[,] input) //change depth matrix to argb matrix , discrete function
        {
            int x = input.GetLength(0), y = input.GetLength(1);
            uint[,] output = new uint[x, y];
            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    int temp = input[i, j];
                    if (temp == -1) output[i, j] = 0xfffffff;
                    else output[i, j] = (uint)0x0000ff << temp;
                }
            }
            return output;
        }
        public static uint[,] ColorMap(double[,] input) //change depth matrix to argb matrix, continuous function
        {
            int x = input.GetLength(0), y = input.GetLength(1);
            uint[,] output = new uint[x, y];
            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    double temp = input[i, j];
                    if (temp == -1) output[i, j] = 0x00000000;
                    else if (temp == 0) output[i, j] = 0xffffffff;
                    else
                    {
                        uint t1, t2, t3;
                        t1 = (uint)Abs(Sin(0.05 * temp + 0) * 230 + 25) << 0;
                        t2 = (uint)Abs(Sin(0.01 * temp + 1) * 230 + 25) << 8;
                        t3 = (uint)Abs(Sin(0.03 * temp + 2) * 230 + 25) << 16;
                        output[i, j] = 0xff000000 + t1 + t2 + t3;
                    }
                }
            }
            return output;
        }
    
    
    public static Point Ratio(Point a)
        {
            //returns screen ratio , useful for keeping 1:1 ratio of fractal image
            Point output = new (1, 1);
            if (a.x < a.y)
            {
                output.x = a.x / a.y;
            }
            else
            {
                output.y = a.y / a.x;
            }
            return output;
        }

    }
}