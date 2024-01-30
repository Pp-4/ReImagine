using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Math;
namespace ReImagine.Obiekty
{
    /// <summary>
    /// klasa reprezentująca liczbę zespoloną , wraz z podstawowymi operacjami
    /// </summary>
    public class ComplexNumber
    {
        public double Re, Im;
        public ComplexNumber(double re, double im)
        {
            Re = re;
            Im = im;
        }
        public ComplexNumber(ComplexNumber a)
        {
            Re = a.Re;
            Im = a.Im;
        }
        public ComplexNumber(string s)
        {
            if (s != "i")
            {
                if (!double.TryParse(s, out Re)) Re = 0;
                Im = 0;
            }
            else
            {
                Re = 0;
                Im = 1;
            }
        }
        public ComplexNumber(double a)
        {
            Re = a; Im = 0;
        }
        public ComplexNumber(int a)
        {
            Re = a; Im = 0;
        }
        public ComplexNumber(Point a)
        {
            Re = a.x;
            Im = a.y;
        }
        public override string ToString() => $"{Re}{(Im == 0 ? "" : Im < 0 ? " - " : " + ")}{(Im != 0 && Im != 1 ? Abs(Im) : "")}{(Im != 0 ? "i" : "")}";
        public Point ToPoint() => new(Re, Im);
        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b) => new(a.Re + b.Re, a.Im + b.Im);
        public static ComplexNumber operator +(double a, ComplexNumber b) => new(a + b.Re, b.Im);
        public static ComplexNumber operator +(ComplexNumber a, double b) => new(a.Re + b, a.Im);
        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b) => new(a.Re - b.Re, a.Im - b.Im);
        public static ComplexNumber operator -(ComplexNumber a) => new(-a.Re, -a.Im);
        public static ComplexNumber operator -(double a, ComplexNumber b) => new(a - b.Re, -b.Im);
        public static ComplexNumber operator -(ComplexNumber a, double b) => new(a.Re - b, a.Im);
        /// <summary>
        /// mnożenie metodą gausa
        /// </summary>
        /// <param name="a">liczba 1</param>
        /// <param name="b">liczba 2</param>
        /// <returns>wynik mnożenia</returns>
        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {//3 mnożenia,3 dodawania,2 odejmowania
            double t1 = b.Re * (a.Re + a.Im);
            double t2 = a.Re * (b.Im - b.Re);
            double t3 = a.Im * (b.Im + b.Re);
            return new(t1 - t3, t1 + t2);
        }
        public static ComplexNumber operator *(double a, ComplexNumber b) => new ComplexNumber(a, 0d) * b;
        public static ComplexNumber operator *(ComplexNumber a, double b) => a * new ComplexNumber(b, 0d);
        /*public static ComplexNumber operator /(ComplexNumber a, ComplexNumber b)//dzielenie naiwne
        {
            if (b.Re != 0 && b.Im != 0)
            {
                var temp = b.Sprzężenie();
                return (a * temp) / (b * temp);
            }
            else if (b.Im == 0) return new(a.Re / b.Re, a.Im / b.Im);
            else return new(a.Im / b.Im, -a.Re / b.Im);
        }*/
        /// <summary>
        /// Dzielenie metodą "gausa"
        /// </summary>
        /// <param name="a">liczba 1</param>
        /// <param name="b">liczba 2</param>
        /// <returns>wynik dzielenia</returns>
        public static ComplexNumber operator /(ComplexNumber a, ComplexNumber b)
        {//5 mnożeń,6 dodawań,2 dzielenia
            double R = b.Re * b.Re + b.Im * b.Im;
            double d0 = a.Re - a.Im;
            double d1 = -(a.Re + a.Im);
            double d2 = (b.Re + b.Im) * a.Im;
            return new((b.Re * d0 + d2) / R, (b.Im * d1 + d2) / R);
        }
        public static ComplexNumber operator /(double a, ComplexNumber b) => new(b.Re / a, b.Im / a);
        public static ComplexNumber operator /(ComplexNumber a, double b) => new(a.Re / b, a.Im / b);
        public static bool operator ==(ComplexNumber a, ComplexNumber b) => a.Re == b.Re && a.Im == b.Im;
        public static bool operator !=(ComplexNumber a, ComplexNumber b) => a.Re != b.Re || a.Im != b.Im;
        public static explicit operator ComplexNumber(Point a) => new(a.x, a.y);
        public double Moduł() => Sqrt(Re * Re + Im * Im);   //Moduł liczby zespolonej ,odległość od (0,0) /abs
        public double Argument() => Atan2(Im, Re);          //Argument liczby zespolonej, kąt od    
        public ComplexNumber Power(double potęga)   //Potęga liczby zespolonej wzorem de Moivre’a
        {
            double temp = Pow(Moduł(), potęga);
            double potA = potęga * Argument();
            double re = temp * Cos(potA), im = temp * Sin(potA);
            if (Im == 0 && potęga != (int)potęga) im = -im;
            return new(re, im);
        }
        public ComplexNumber Absolute() => new(Abs(Re), Abs(Im));
        public ComplexNumber RAbs() => new(Abs(Re), Im);
        public ComplexNumber IAbs() => new(Re, Abs(Im));
        public ComplexNumber Sprzężenie() => new(Re, -Im);//Sprzężenie - negacja części urojonej
        public override int GetHashCode() => 0;
        public override bool Equals(object? obj) => base.Equals(obj);
        public double Real() => Re;
        public double Img() => Re;
    }
}