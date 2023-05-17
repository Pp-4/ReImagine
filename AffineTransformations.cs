namespace ReImagine
{
    public static class AffineTransformations//Przekształcenia związane z widokiem kamery
    {
        public static Range<Point> Zoom(double SkalaPrzybliżenia, Range<Point> Kamera, Point PunktPrzybliżenia)//Przybliżanie kamery w punkcie docelowym
        {
            Kamera.min -= PunktPrzybliżenia;
            Kamera.max -= PunktPrzybliżenia;   //przesunięcie kamery tak, aby Punkt przybliżenia znajdował się w (0,0)

            Kamera.min /= SkalaPrzybliżenia;
            Kamera.max /= SkalaPrzybliżenia;   //przybliżenie o skalę

            Kamera.min += PunktPrzybliżenia;
            Kamera.max += PunktPrzybliżenia;   //Przesunięcie kamery z powrotem

            return Kamera;//Zwraca nową pozycję kamery , już po przybliżeniu
        }

        public static (Range<Point>, Point[]) Pan(Range<Point> Kamera, Point[] PozycjeReferencyjne)//Przesuwanie kamery
        {
            Point delta = PozycjeReferencyjne[0] - PozycjeReferencyjne[1];
            Kamera.min -= delta;
            Kamera.max -= delta;
            PozycjeReferencyjne[0] -= delta;
            PozycjeReferencyjne[1] -= delta;

            return (Kamera, PozycjeReferencyjne);
        }
        public static Range<Point> Ratio(Range<Point> Kamera, Point RozmiarOdniesienia)//Zmiana proporcji kamery
        {//Rozmiar odniesienia może być wymiarem źródłowym, proporcjami, lub znormalizowanymi proporcjami
            Point proporcja = Ratio(RozmiarOdniesienia) / Ratio(Kamera.min - Kamera.max);//o ile % zmieniły się proporcje kamery
            Point środek = (Kamera.max + Kamera.min) / 2;

            Kamera.min -= środek;
            Kamera.max -= środek;

            Kamera.min *= proporcja;
            Kamera.max *= proporcja;

            Kamera.min += środek;
            Kamera.max += środek;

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