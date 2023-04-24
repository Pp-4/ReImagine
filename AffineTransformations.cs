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
        public static Range<Point> Ratio()//Zmiana proporcji kamery
        {
            return new(new(0, 0), new(0, 0));
        }
    }
}