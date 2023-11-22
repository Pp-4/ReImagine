using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReImagine
{
    /// <summary>
    /// Przechowuje stan programu
    /// </summary>
    class Stan
    {
        /*
        Wyjaśnienie pojęć:
        Płótno - obszar wewnątrz elementu canvas, na którym program rysuje fraktale
        Obraz - graficzny wynik obliczeń, który po konwersji zostanie narysowany na płótnie

        Pozycja fizyczna - para zmiennych x i y odnoszących się do pozycji punktu na płótnie
        Pozycja logiczna - para zmiennych Re i Im odnoszących się do pozycji punktu na obrazie

        Istnienie systemu fizycznego i logicznego wynika z konieczności
        separacji warstwy fizycznej(ekranu, okna) mierzonej w pikselach
        od warstwy logicznej(obliczeń) mierzonej liczbami zespolonymi
        */
        public Point PozFizMyszki;
        //public static List<(Point, bool)> PozLogicznaMyszki = new List<(Point, bool)> { (new(0, 0), false), (new(0, 0), false) };
        public Point[] PozLogMyszki;//obecna oraz poprzednia pozycja logiczna myszki
        public ComplexNumber C;//początkowa pozycja C
        public Range<Point> RozmiarFizyczny;//wymiary w którym odbywa się rysowanie wyrażone w px
        public Range<Point> Kamera;//obszar kamery , wyrażony jako para punktów : min(x,y) i max(x,y)
        public int MaksIteracji;//maksymalna liczba iteracji
        public double SkalaRysowania;//skala mniejsza niż 100 spowoduje zmniejszenie rozdzielczości
        public bool JuliaMode;//przęłączanie trybu julli
        public bool RelativeJuliaPosition;//przełączanie między wyborem nowego c a modyfikacją starego
        public int WybranyWzór;//indeks wybranego wzoru z listy wzorów
        public List<string> Informacje;//zmienna przechowująca tekst do wypisania
        public ComplexNumber[] DodatkoweZmienne;//chyba do usunięcia
        public bool TempResolution;
        public Stan()
        {
            PozFizMyszki = new(0, 0);
            PozLogMyszki = new Point[2] { new(0, 0), new(0, 0) };
            C = new(0.3305, -0.041);
            RozmiarFizyczny = new(new(0, 0), new(100, 100));
            Kamera = new(new(-2, -2), new(2, 2));
            MaksIteracji = 20;
            SkalaRysowania = 100;
            JuliaMode = false;
            RelativeJuliaPosition = false;
            WybranyWzór = 0;
            Informacje = new(new string[100]);
            DodatkoweZmienne = new ComplexNumber[] { new(0, 0), new(0, 0), new(0, 0), new(0, 0) };
            TempResolution = true;
        }
    }
}