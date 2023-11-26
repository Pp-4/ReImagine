using static System.Math;
using obiekty;
namespace ReImagine
{
    public class Conv //methods for changing numbers between canvas range and internal range
    {

        public static Point NormalizePonit(Point a, Point min, Point max) => new(Abs(min.x - a.x) / Abs(max.x - min.x), Abs(min.y - a.y) / Abs(max.y - min.y));
        //nomalizes point on (0 to 1) scale

        public static Point DenormalizePonit(Point a, Point min, Point max) => new(a.x * Abs(max.x - min.x) + min.x, a.y * Abs(max.y - min.y) + min.y);
        //denomalizes point on (Min to Max) scale
        public static Point PositionMap(Point position, Range<Point> source, Range<Point> dest) =>
            DenormalizePoint(NormalizePoint(position, source.Min, source.Max), dest.Min, dest.Max);//możliwe ,że source is dest są na odwrót

        public static Point DenormalizePoint(Point position, Point min, Point max) =>
            new(
                position.x * Abs(max.x - min.x) + min.x,
                position.y * Abs(max.y - min.y) + min.y
            );
        public static Point NormalizePoint(Point position, Point min, Point max) =>
            new(
                Abs(min.x - position.x) / Abs(max.x - min.x),
                Abs(min.y - position.y) / Abs(max.y - min.y)
            );
        public static int StrToInt(string a) => int.TryParse(a, out int b) ? b : -1;
        //try convert string to number , return -1 if fail
    }
}