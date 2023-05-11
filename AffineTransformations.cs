using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReImagine
{
    public static class AffineTransformations//Przekształcenia związane z widokiem kamery
    {
        public static Range<Point> Zoom(double SkalaPrzybliżenia, Range<Point> Kamera, Point PunktPrzybliżenia)//Przybliżanie kamery w punkcie docelowym
        {
            Point tempMin = Kamera.min;
            Point tempMax = Kamera.max;

            tempMin -= PunktPrzybliżenia;
            tempMax -= PunktPrzybliżenia;            //przesunięcie kamery tak, aby Punkt przybliżenia znajdował się w (0,0)

            tempMin /= SkalaPrzybliżenia;
            tempMax /= SkalaPrzybliżenia;   //przybliżenie o skalę

            tempMin += PunktPrzybliżenia;
            tempMax += PunktPrzybliżenia;            //Przesunięcie kamery z powrotem

            return new(tempMin, tempMax);//Zwraca nową pozycję kamery , już po przybliżeniu
        }

        public static Range<Point> Pan(Range<Point> Kamera, Point Offset)//Przesuwanie kamery
        {
            Point tempMin = Kamera.min;
            Point tempMax = Kamera.max;

            tempMin -= Offset;
            tempMax -= Offset;           //przesunięcie kamery o offset

            return new(tempMin, tempMax);
        }
        public static (Range<Point>,string) Ratio(Range<Point> Kamera, Point RozmiarOdniesienia)//Zmiana proporcji kamery
        {//Rozmiar odniesienia może być wymiarem źródłowym, proporcjami, lub znormalizowanymi proporcjami
            Point temp = Ratio(RozmiarOdniesienia) / Ratio(Kamera.min - Kamera.max);//o ile % zmieniły się proporcje kamery
            Point temp2 = (Kamera.max + Kamera.min)/2;
            Kamera.min -= temp2;
            Kamera.max -= temp2;
            Kamera.min *= temp;
            Kamera.max *= temp;
            Kamera.min += temp2;
            Kamera.max += temp2;
            return (Kamera,$"\n{temp2}");
        }
        public static Point Ratio(Point a)
        {//zwraca znormalizowane proporcje ekranu
            Point output = new(1, 1);
            if (a.x < a.y) output.x = a.x / a.y;
            else output.y = a.y / a.x; //Do przemyślenia
            return output;
        }
    }
}