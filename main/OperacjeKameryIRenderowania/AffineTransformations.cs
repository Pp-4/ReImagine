using obiekty;
namespace ReImagine
{
    public static class AffineTransformations//Przekształcenia związane z widokiem kamery
    {
        public static Range<Point> Zoom(double SkalaPrzybliżenia, Range<Point> Kamera, Point PunktPrzybliżenia)//Przybliżanie kamery w punkcie docelowym
        {
            Kamera.Min -= PunktPrzybliżenia;
            Kamera.Max -= PunktPrzybliżenia;   //przesunięcie kamery tak, aby Punkt przybliżenia znajdował się w (0,0)

            Kamera.Min /= SkalaPrzybliżenia;
            Kamera.Max /= SkalaPrzybliżenia;   //przybliżenie o skalę

            Kamera.Min += PunktPrzybliżenia;
            Kamera.Max += PunktPrzybliżenia;   //Przesunięcie kamery z powrotem

            return Kamera;//Zwraca nową pozycję kamery , już po przybliżeniu
        }

        public static (Range<Point>, Point[]) Pan(Range<Point> Kamera, Point[] PozycjeReferencyjne)//Przesuwanie kamery
        {
            Point delta = PozycjeReferencyjne[0] - PozycjeReferencyjne[1];
            Kamera.Min -= delta;
            Kamera.Max -= delta;
            PozycjeReferencyjne[0] -= delta;
            PozycjeReferencyjne[1] -= delta;

            return (Kamera, PozycjeReferencyjne);
        }
        public static Range<Point> Ratio(Range<Point> Kamera, Point RozmiarOdniesienia)//Zmiana proporcji kamery
        {//Rozmiar odniesienia może być wymiarem źródłowym, proporcjami, lub znormalizowanymi proporcjami
            Point proporcja = Ratio(RozmiarOdniesienia) / Ratio(Kamera.Min - Kamera.Max);//o ile % zmieniły się proporcje kamery
            Point środek = (Kamera.Max + Kamera.Min) / 2;

            Kamera.Min -= środek;
            Kamera.Max -= środek;

            Kamera.Min *= proporcja;
            Kamera.Max *= proporcja;

            Kamera.Min += środek;
            Kamera.Max += środek;

            return Kamera;
        }
        private static Point Ratio(Point a)
        {//zwraca znormalizowane proporcje ekranu
            Point output = new(1, 1);
            if (a.x < a.y) output.x = a.x / a.y;
            else output.y = a.y / a.x; //Do przemyślenia
            return output;
        }
    }
}