using ReImagine.Obiekty;
namespace ReImagine
{
    /// <summary>
    /// Przekształcenia związane z widokiem kamery
    /// </summary>
    public static class AffineTransformations
    {
        /// <summary>
        /// Przybliżanie kamery w punkcie docelowym
        /// </summary>
        /// <param name="SkalaPrzybliżenia">Skala przybliżenia</param>
        /// <param name="Kamera">Pozycje LD i PG kamery</param>
        /// <param name="PunktPrzybliżenia">Miejsce przybliżania kamery</param>
        /// <returns>nowa pozycja kamery po przybliżeniu</returns>
        public static Range<Point> Zoom(double SkalaPrzybliżenia, Range<Point> Kamera, Point PunktPrzybliżenia)
        {
            Kamera.Min -= PunktPrzybliżenia;
            Kamera.Max -= PunktPrzybliżenia;   //przesunięcie kamery tak, aby Punkt przybliżenia znajdował się w (0,0)

            Kamera.Min /= SkalaPrzybliżenia;
            Kamera.Max /= SkalaPrzybliżenia;   //przybliżenie o skalę

            Kamera.Min += PunktPrzybliżenia;
            Kamera.Max += PunktPrzybliżenia;   //Przesunięcie kamery z powrotem

            return Kamera;
        }
        /// <summary>
        /// Przesuwa kamerę bazując na różnicach w pozycji urządzenia wskazującego
        /// </summary>
        /// <param name="Kamera">Pozycje LD i PG kamery</param>
        /// <param name="PozycjeReferencyjne">2 kolejne pozycje urządzenia wskazującego</param>
        /// <returns>przesunięta kamera</returns>
        public static (Range<Point>, Point[]) Pan(Range<Point> Kamera, Point[] PozycjeReferencyjne)
        {
            Point delta = PozycjeReferencyjne[0] - PozycjeReferencyjne[1];
            Kamera.Min -= delta;
            Kamera.Max -= delta;
            PozycjeReferencyjne[0] -= delta;
            PozycjeReferencyjne[1] -= delta;

            return (Kamera, PozycjeReferencyjne);
        }
        /// <summary>
        /// Zmienia proporcje kamery
        /// </summary>
        /// <param name="Kamera">Pozycje LD i PG kamery</param>
        /// <param name="RozmiarOdniesienia">Rozmiar odniesienia może być wymiarem źródłowym, proporcjami, lub znormalizowanymi proporcjami</param>
        /// <returns>kamera z nowymi proporcjami</returns>
        public static Range<Point> Ratio(Range<Point> Kamera, Point RozmiarOdniesienia)//Zmiana proporcji kamery
        { 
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
        /// <summary>
        /// Oblicza proporcję mie=ędzy wymiarami obrazu
        /// </summary>
        /// <param name="a">Wymiary obszaru</param>
        /// <returns>znormalizowane proporcje ekranu</returns>
        private static Point Ratio(Point a)
        {
            Point output = new(1, 1);
            if (a.x < a.y) output.x = a.x / a.y;
            else output.y = a.y / a.x; //Do przemyślenia
            return output;
        }
    }
}