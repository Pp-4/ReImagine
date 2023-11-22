using static System.Math;

namespace TestParsera
{
    public class ComplexNumber//klasa reprezentująca liczbę zespoloną , wraz z podstawowymi operacjami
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
            if (b.Re != 0 && b.Im != 0)
            {
                var temp = b.Sprzężenie();
                return (a * temp) / (b * temp);
            }
            else if (b.Im == 0) return new(a.Re / b.Re, a.Im / b.Im);
            else return new(a.Im / b.Im, -a.Re / b.Im);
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
        public ComplexNumber Sprzężenie() => new(Re, -Im);//Sprzężenie - negacja części urojonej
        public override int GetHashCode() => 0;
        public override bool Equals(object? obj) => base.Equals(obj);
        public double Real() => Re;
        public double Img() => Re;
    }
    public class Point//klasa reprezuntująca parę x,y wraz z postawowymi operacjami
    {
        public double x, y;
        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }
        public Point(ComplexNumber a)
        {
            x = a.Re;
            y = a.Im;
        }
        /*public Point(System.Windows.Point a)
        {
            x = a.X;
            y = a.Y;
        }
        public Point(System.Drawing.Point a)
        {
            x = a.X;
            y = a.Y;
        }*/
        public override string ToString() => $"re:{x}, im:{y}";
        public ComplexNumber ToComplex() => new(x, y);

        public static Point operator +(Point a, Point b) => new(a.x + b.x, a.y + b.y);
        public static Point operator +(double a, Point b) => new(a + b.x, a + b.y);
        public static Point operator +(Point a, double b) => new(a.x + b, a.y + b);

        public static Point operator -(Point a, Point b) => new(a.x - b.x, a.y - b.y);
        public static Point operator -(double a, Point b) => new(a - b.x, a - b.y);
        public static Point operator -(Point a, double b) => new(a.x - b, a.y - b);

        public static Point operator *(Point a, double b) => new(a.x * b, a.y * b);
        public static Point operator *(double a, Point b) => new(a * b.x, a * b.y);
        public static Point operator *(Point a, Point b) => new(a.x * b.x, a.y * b.y);

        public static Point operator /(Point a, double b) => new(a.x / b, a.y / b);
        public static Point operator /(double a, Point b) => new(a / b.x, a / b.y);
        public static Point operator /(Point a, Point b) => new(a.x / b.x, a.y / b.y);
        //public static explicit operator Point(System.Windows.Point v) => new(v);
        //public static explicit operator Point(System.Drawing.Point v) => new(v);
    }
    public struct Range<T>(T min, T max)//wartości skrajne przedziału min max
    {
        public T Min { get; set; } = min;
        public T Max { get; set; } = max;
    }
    public struct IntegralPoint(int x, int y)//dla trzymania rzeczy takich jak rozdzielczość itp , generalnie wartości bez przecinków
    {
        public int X { get; set; } = x;
        public int Y { get; set; } = y;
    }
}