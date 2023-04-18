using static System.Math;

namespace ReImagine
{
    public class Conv //methods for changing numbers between canvas range and internal range
    {

        public static Point NormalizePonit(Point a, Point min, Point max) => new(Abs(min.x - a.x) / Abs(max.x - min.x), Abs(min.y - a.y) / Abs(max.y - min.y));
        //nomalizes point on (0 to 1) scale

        public static Point DenormalizePonit(Point a, Point min, Point max) => new(a.x * Abs(max.x - min.x) + min.x, a.y * Abs(max.y - min.y) + min.y);
        //denomalizes point on (Min to Max) scale
        public static Point PositionMap(Point position,Point min1, Point max1, Point min2, Point max2) =>
            DenormalizePoint(NormalizePoint(position, min1, max1), min2, max2);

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
        public static Point Ratio(Point a)
        {
            //returns screen ratio , useful for keeping 1:1 ratio of image
            Point output = new(1, 1);
            if (a.x < a.y)
            {
                output.x = a.x / a.y;
            }
            else
            {
                output.y = a.y / a.x;
            }
            return output;
        }

    }
}