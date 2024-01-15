using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReImagine.Obiekty
{
    /// <summary>
    /// klasa reprezuntująca parę x,y wraz z postawowymi operacjami
    /// </summary>
    public class Point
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
        public Point() {
            x = 0;
            y = 0;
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
        public static Range<Point> operator +(Point a, Range<Point> b) => new(new(a.x + b.Min.x, a.y + b.Min.y), new(a.x + b.Max.x, a.y + b.Max.y));
        public static Range<Point> operator +(Range<Point> b, Point a) => new(new(a.x + b.Min.x, a.y + b.Min.y), new(a.x + b.Max.x, a.y + b.Max.y));

        public static Point operator -(Point a) => new(-a.x, -a.y);
        public static Point operator -(Point a, Point b) => new(a.x - b.x, a.y - b.y);
        public static Point operator -(double a, Point b) => new(a - b.x, a - b.y);
        public static Point operator -(Point a, double b) => new(a.x - b, a.y - b);
        public static Range<Point> operator -(Point a, Range<Point> b) => new(new(a.x - b.Min.x, a.y - b.Min.y), new(a.x - b.Max.x, a.y - b.Max.y));
        public static Range<Point> operator -(Range<Point> b, Point a) => new(new(a.x - b.Min.x, a.y - b.Min.y), new(a.x - b.Max.x, a.y - b.Max.y));

        public static Point operator *(Point a, double b) => new(a.x * b, a.y * b);
        public static Point operator *(double a, Point b) => new(a * b.x, a * b.y);
        public static Point operator *(Point a, Point b) => new(a.x * b.x, a.y * b.y);

        public static Point operator /(Point a, double b) => new(a.x / b, a.y / b);
        public static Point operator /(double a, Point b) => new(a / b.x, a / b.y);
        public static Point operator /(Point a, Point b) => new(a.x / b.x, a.y / b.y);
    }
}
