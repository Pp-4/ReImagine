using System;
using System.Numerics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static System.Math;

using ReImagine.Obiekty;
namespace ReImagine
{
    static class Draw//convert matrix to image
    {
        public static BitmapSource DrawImage(uint[,] pixels)// convert argb int array to bitmap ; i didnt wrote this , best to not touch
        {
            int resX = pixels.GetUpperBound(0) + 1;
            int resY = pixels.GetUpperBound(1) + 1;

            WriteableBitmap writableImg = new(resX, resY, 96, 96, PixelFormats.Bgr32, null);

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

            WriteableBitmap writableImg = new(resX, resY, 96, 96, PixelFormats.Bgr32, null);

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
        public static uint[,] ColorMap(double[,] input, double R = 0.05, double G = 0.01, double B = 0.03) //change depth matrix to argb matrix, continuous function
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
                        t1 = (uint)Abs(Sin(R * temp + 0) * 230 + 25) << 0;
                        t2 = (uint)Abs(Sin(G * temp + 1) * 230 + 25) << 8;
                        t3 = (uint)Abs(Sin(B * temp + 2) * 230 + 25) << 16;
                        output[i, j] = 0xff000000 + t1 + t2 + t3;
                    }
                }
            }
            return output;
        }
        /// <summary>
        /// Funkcja mapująca czasy ucieczki na kolor, wersja rozbudowana
        /// </summary>
        /// <param name="czasyUcieczki">macierz wynikowa z obliczeń fraktalu</param>
        /// <param name="przesPoziome">tablica z przesunięciami fazy wartości kanałów RGB</param>
        /// <param name="częstotliwości">tablica z częśtotliwościami kanałów RGB</param>
        /// <param name="fala">stopień 'zakrzywienia' fal kanałów RGB</param>
        /// <param name="przesPionowe">przesunięcie fal kanałów RGB</param>
        /// <returns>macierz reprezentująca obraz narysowany na podstawie obliczeń fraktalu</returns>
        public static uint[,] RozszerzonaMapaKolorów(double[,] czasyUcieczki, double[] przesPoziome, double[] częstotliwości, int fala, int przesPionowe)
        {
            if (przesPoziome.Length != 3 || częstotliwości.Length != 3) throw new Exception("Nieprawidłowa ilosć kanałów!");
            if (fala > 255 || fala < -255 || przesPionowe > 255) throw new Exception("Nieprawidłowa wartosć!");
            int x = czasyUcieczki.GetLength(0), y = czasyUcieczki.GetLength(1);
            uint[,] wynik = new uint[x, y];
            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    double temp = czasyUcieczki[i, j];
                    if (temp == -1) wynik[i, j] = 0xff000000;//czarny dla przekroczonej ilości operacji
                    else if (temp == 0) wynik[i, j] = 0xffffffff;// biały dla zera operacji
                    else
                    {
                        uint R, G, B;
                        const double część1 = PI / 50;//skalauje 0-255 do 0-1
                        int część2 = 255 - fala - przesPionowe;//sin(...)*c+(255-c)-d
                        R = (uint)Abs(Sin(częstotliwości[0] / 1024 * temp + część1 * przesPoziome[0]) * fala + część2) << 16;
                        G = (uint)Abs(Sin(częstotliwości[1] / 1024 * temp + część1 * przesPoziome[1]) * fala + część2) << 8;
                        B = (uint)Abs(Sin(częstotliwości[2] / 1024 * temp + część1 * przesPoziome[2]) * fala + część2) << 0;
                        wynik[i, j] = 0xff000000 + R + G + B;
                    }
                }
            }
            return wynik;
        }
        /// <summary>
        /// Funkcja mapująca czasy ucieczki na kolor, wersja rozbudowana z użyciem wektorów
        /// </summary>
        /// <param name="czasyUcieczki">macierz wynikowa z obliczeń fraktalu</param>
        /// <param name="gradient"></param>
        /// <returns></returns>
        public static uint[,] MapaKolorówSIMD(double[,] czasyUcieczki, Gradient gradient)
        {
            int x = czasyUcieczki.GetLength(0), y = czasyUcieczki.GetLength(1);
            uint[,] wynik = new uint[x, y];
            Vector3 fpi = new(MathF.PI / 50);//skalauje 0-255 do 0-1
            float przesunięcie = 255 - gradient.C - gradient.D;//sin(...)*c+(255-c)-d
            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    float temp = (float)czasyUcieczki[i, j];
                    if (temp == -1) wynik[i, j] = 0xff000000;    //czarny dla max operacji
                    else if (temp == 0) wynik[i, j] = 0xffffffff;// biały dla zera operacji
                    else
                    {
                        Vector3 RGB = gradient.Częstotliowść / 1024 * temp + fpi * gradient.Faza;
                        uint R = (uint)Abs(MathF.Sin(RGB[0]) * gradient.C + przesunięcie) << 16;
                        uint G = (uint)Abs(MathF.Sin(RGB[1]) * gradient.C + przesunięcie) << 8;
                        uint B = (uint)Abs(MathF.Sin(RGB[2]) * gradient.C + przesunięcie) << 0;
                        wynik[i, j] = 0xff000000 + R + G + B;//ARGB
                    }
                }
            }
            return wynik;
        }

    }
}