using ReImagine.Obiekty;
namespace ComplexMath
{
    public static class Complex
    {
        public static ComplexNumber Power(ComplexNumber a, double b)
        {
            double temp = Math.Pow(a.Moduł(), b);
            double potA = b * a.Argument();
            double re = temp * Math.Cos(potA), im = temp * Math.Sin(potA);
            if (a.Im == 0 && b != (int)b) im = -im;
            return new(re, im);
        }
        public static double Power(double a, double b) => Math.Pow(a, b);

        public static ComplexNumber Absolute(ComplexNumber a) => a.Absolute();
        public static double Absolute(double a) => Math.Abs(a);

        public static double Img(ComplexNumber a) => a.Im;
        public static double Img(double a) => 0;

        public static double Real(ComplexNumber a) => a.Re;
        public static double Real(double a) => a;

        public static ComplexNumber Sprzężenie(ComplexNumber a) => a.Sprzężenie();
        public static double Sprzężenie(double a) => a;

        public static double Moduł(ComplexNumber a) => a.Moduł();
        public static double Moduł(double a) => a;

        public static double Argument(ComplexNumber a) => a.Argument();
        public static double Argument(double a) => a;
    }
}