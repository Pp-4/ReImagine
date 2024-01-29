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
        public static ComplexNumber Rabs(ComplexNumber a) => a.RAbs();
        public static double Rabs(double a) => Math.Abs(a);
        public static ComplexNumber Iabs(ComplexNumber a) => a.IAbs();
        public static double Iabs(double _) => 0;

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

        /// <summary>
        /// oblicza jednocześnie cos  i sin
        /// </summary>
        /// <param name="a">x</param>
        /// <returns>cos x, sin x</returns>
        public static (ComplexNumber cos, ComplexNumber sin) COSSIN(ComplexNumber a)
        {
            double c1 = Math.Cos(a.Re);
            double s1 = Math.Sin(a.Re);
            double c2 = Math.Cosh(a.Im);
            double s2 = Math.Sinh(a.Im);
            return (new(c1 * c2, -s1 * s2), new(-c1 * s2, c2 * s1));
        }
        public static ComplexNumber Cos(ComplexNumber a) => COSSIN(a).cos;
        public static double Cos(double a) => Math.Cos(a);

        public static ComplexNumber Sin(ComplexNumber a) => COSSIN(a).sin;
        public static double Sin(double a) => Math.Sin(a);

        public static ComplexNumber Tan(ComplexNumber a)
        {
            (ComplexNumber c1, ComplexNumber c2) = COSSIN(a);
            return c2 / c1;
        }
        public static double Tan(double a) => Math.Tan(a);

        public static ComplexNumber Cot(ComplexNumber a)
        {
            (ComplexNumber c1, ComplexNumber c2) = COSSIN(a);
            return c1 / c2;
        }
        public static double Cot(double a) => 1d / Math.Tan(a);
    }
}