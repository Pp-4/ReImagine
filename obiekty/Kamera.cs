using ReImagine.Obiekty;
namespace ReImagine.Obiekty
{
    public class Kamera
    {
        public Range<Point> MinMax;
        public Range<Point> MinMaxP;
        public Range<Point> FizMinMax;
        public Point Delta = new();
        public bool Przesunięto = false;
        public Kamera(Point Min, Point Max)
        {
            MinMax = new Range<Point>(Min, Max);
            MinMaxP = new Range<Point>(Min, Max);
            FizMinMax = new Range<Point>(new(),new());
        }
        public Kamera(Range<Point> MinMax)
        {
            this.MinMax = MinMax;
            this.MinMaxP = MinMax;
            FizMinMax = new Range<Point>(new(), new());
        }
        public void Pan(Range<Point> Przesunięcie)
        {
            MinMaxP = MinMax;
            MinMax = Przesunięcie;
            Delta = MinMax.Min - MinMaxP.Min;
            Przesunięto = true;
        }
    }
}