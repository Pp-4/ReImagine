using System;
using System.Numerics;

namespace ReImAv.Models;

public static class Draw
{
    /// <summary>
    /// Funkcja mapująca czasy ucieczki na kolor, wersja rozbudowana z użyciem wektorów
    /// </summary>
    /// <param name="czasyUcieczki">macierz wynikowa z obliczeń fraktalu</param>
    /// <param name="gradient"></param>
    /// <returns></returns>
    public static uint[,] MapaKolorówSIMD(double[,] czasyUcieczki, GradientSettings gradient)
    {
        int x = czasyUcieczki.GetLength(0), y = czasyUcieczki.GetLength(1);
        uint[,] wynik = new uint[x, y];
        Vector3 fpi = new(MathF.PI / 50);//skalauje 0-255 do 0-1
        Vector3 fpiGradient = fpi * gradient.Phase;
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
                    Vector3 RGB = gradient.Frequency / 1024 * temp + fpiGradient;
                    uint R = (uint)MathF.Abs(MathF.Sin(RGB[0]) * gradient.C + przesunięcie) << 16;
                    uint G = (uint)MathF.Abs(MathF.Sin(RGB[1]) * gradient.C + przesunięcie) << 8;
                    uint B = (uint)MathF.Abs(MathF.Sin(RGB[2]) * gradient.C + przesunięcie) << 0;
                    wynik[i, j] = 0xff000000 + R + G + B;//ARGB
                }
            }
        }
        return wynik;
    }
    /// <summary>
    /// Tworzy macierz o podanych wartościach i uzupełnia wszystkie komórki numerem kolumny
    /// </summary>
    public static double[,] CreateMatrix(double width, double height)
    {
        double[,] matrix = new double[(int)width, (int)height];
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                matrix[i, j] = i;
            }
        }
        return matrix;
    }
}
