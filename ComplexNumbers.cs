using System;
using static System.Math;
namespace ReImagine
{
    public class ComplexNumber//klasa reprezenutjąca liczbę zespoloną , wraz z podstawowaymi operacjami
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

        public static explicit operator ComplexNumber(Point a)
        {
            return new(a.x,a.y);
        }

        public double Abs() => Sqrt(Re * Re + Im * Im);//Wartość absolutna (działa jak c=sqrt(a^2+b^2))
        public ComplexNumber Absolute() => new(Re >= 0 ? Re : -Re, Im >= 0 ? Im : -Im);//bardziej klasyczna wartość abolutna
        public ComplexNumber Conjugate() => new(Re, -Im);//Wartość sprzężona  (część urojona *-1)
    }
}