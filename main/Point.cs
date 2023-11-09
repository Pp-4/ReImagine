namespace ReImagine
{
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
        public Point(System.Windows.Point a)
        {
            x = a.X;
            y = a.Y;
        }
        public Point(System.Drawing.Point a)
        {
            x = a.X;
            y = a.Y;
        }
        public override string ToString() => $"x:{x}, y:{y}";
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
        public static explicit operator Point(System.Windows.Point v) => new(v);
        public static explicit operator Point(System.Drawing.Point v) => new(v);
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