using System;
using static System.Math;
namespace ReImagine
{
    public class ComplexNumber//klasa reprezentująca liczbę zespoloną , wraz z podstawowymi operacjami
    {
        public double Re, Im;
        public ComplexNumber(double re, double im)
        {
            Re = re;
            Im = im;
        }
        public ComplexNumber(Point a)
        {
            Re = a.x;
            Im = a.y;
        }
        public override string ToString() => $"{Re} + {Im}i";
        public Point ToPoint() => new(Re, Im);
        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b) => new(a.Re + b.Re, a.Im + b.Im);
        public static ComplexNumber operator +(double a, ComplexNumber b) => new(a + b.Re, b.Im);
        public static ComplexNumber operator +(ComplexNumber a, double b) => new(a.Re + b, a.Im);
        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b) => new(a.Re - b.Re, a.Im - b.Im);
        public static ComplexNumber operator -(double a, ComplexNumber b) => new(a - b.Re, b.Im);
        public static ComplexNumber operator -(ComplexNumber a, double b) => new(a.Re - b, a.Im);
        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)//mnożenie
        {
            double re = (a.Re * b.Re) - (a.Im * b.Im);
            double im = (a.Im * b.Re) + (a.Re * b.Im);
            return new(re, im);
        }
        public static ComplexNumber operator *(double a, ComplexNumber b) => new ComplexNumber(a, 0d) * b;
        public static ComplexNumber operator *(ComplexNumber a, double b) => a * new ComplexNumber(b, 0d);
        public static ComplexNumber operator /(ComplexNumber a, ComplexNumber b)//dzielenie
        {
            double divisor = (b.Re * b.Re + b.Im * b.Im);
            double re = (a.Re * b.Re) + (a.Im * b.Im);
            double im = (a.Im * b.Re) - (a.Re * b.Im);
            return new(re / divisor, im / divisor);
        }
        public static ComplexNumber operator /(double a, ComplexNumber b) => new ComplexNumber(a, 0d) / b;
        public static ComplexNumber operator /(ComplexNumber a, double b) => a / new ComplexNumber(b, 0d);

        public static explicit operator ComplexNumber(Point a) => new(a.x,a.y);

        public double Moduł() => Sqrt(Re * Re + Im * Im);   //Moduł liczby zespolonej (działa jak c=sqrt(a^2+b^2))
        public double Argument() => Atan2(Im,Re);             //Argument liczby zespolonej
        public ComplexNumber Power(double potęga)//Potęga liczby zespolonej wzorem de Moivre’a
        {
            var M = Moduł();
            var A = Argument();
            var temp = Pow(M, potęga);
            return new( temp * Cos(potęga * A), temp * Sin(potęga * A));
        }
        public ComplexNumber Absolute() => new(Re >= 0 ? Re : -Re, Im >= 0 ? Im : -Im);//bardziej klasyczna wartość absolutna
        public ComplexNumber Conjugate() => new(Re, -Im);//Wartość sprzężona  (część urojona *-1)
        public ComplexNumber AntiConjugate() => new(-Re, Im);//nwm czy to jest do czegoś potrzebne
    }
}   