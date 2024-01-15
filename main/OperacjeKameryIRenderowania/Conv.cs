using static System.Math;
using ReImagine.Obiekty;
namespace ReImagine
{
    /// <summary>
    /// Metody normalizowania pomiędzy obrazem ,a stanem logicznym
    /// </summary>
    public class Conv
    {

        /// <summary>
        /// Normalizuje punkt do skali 0-1
        /// </summary>
        /// <param name="punkt"> Punkt do normalizacji</param>
        /// <param name="min">Wejściowy zakres minimalny</param>
        /// <param name="max">Wejściowy zakres maksymalny</param>
        /// <returns>znormalizowany punkt</returns>
        public static Point NormalizePonit(Point punkt, Point min, Point max) => new(Abs(min.x - punkt.x) / Abs(max.x - min.x), Abs(min.y - punkt.y) / Abs(max.y - min.y));

        /// <summary>
        /// Normalizuje punkt do skali min-max
        /// </summary>
        /// <param name="punkt"> Punkt do normalizacji</param>
        /// <param name="min">Wyjściowy zakres minimalny</param>
        /// <param name="max">Wyjściowy zakres maksymalny</param>
        /// <returns>znormalizowany punkt</returns>
        public static Point DenormalizePonit(Point punkt, Point min, Point max) => new(punkt.x * Abs(max.x - min.x) + min.x, punkt.y * Abs(max.y - min.y) + min.y);

        /// <summary>
        /// Mapuje punkt na nowe koordynaty
        /// </summary>
        /// <param name="punkt">punkt</param>
        /// <param name="source">skala wejściowa</param>
        /// <param name="dest">skala wyjściowa</param>
        /// <returns>zmapowany punkt</returns>
        public static Point PositionMap(Point punkt, Range<Point> source, Range<Point> dest) =>
            DenormalizePoint(NormalizePoint(punkt, source.Min, source.Max), dest.Min, dest.Max);//możliwe ,że source is dest są na odwrót

        /// <summary>
        /// Normalizuje punkt do skali min-max
        /// </summary>
        /// <param name="punkt"> Punkt do normalizacji</param>
        /// <param name="min">Wyjściowy zakres minimalny</param>
        /// <param name="max">Wyjściowy zakres maksymalny</param>
        /// <returns>znormalizowany punkt</returns>
        public static Point DenormalizePoint(Point punkt, Point min, Point max) =>
            new(
                punkt.x * Abs(max.x - min.x) + min.x,
                punkt.y * Abs(max.y - min.y) + min.y
            );

        /// <summary>
        /// Normalizuje punkt do skali 0-1
        /// </summary>
        /// <param name="punkt"> Punkt do normalizacji</param>
        /// <param name="min">Wejściowy zakres minimalny</param>
        /// <param name="max">Wejściowy zakres maksymalny</param>
        /// <returns>znormalizowany punkt</returns>
        public static Point NormalizePoint(Point punkt, Point min, Point max) =>
            new(
                Abs(min.x - punkt.x) / Abs(max.x - min.x),
                Abs(min.y - punkt.y) / Abs(max.y - min.y)
            );
        public static int StrToInt(string a) => int.TryParse(a, out int b) ? b : -1;
    }
}