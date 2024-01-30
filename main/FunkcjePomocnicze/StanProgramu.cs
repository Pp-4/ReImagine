using System;
using System.Collections.Generic;
using System.Security.Policy;
using ReImagine.Obiekty;
namespace ReImagine.FunkcjePomocnicze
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
        public Kamera Kamera;//obszar kamery fiz oraz log
        public int MaksIteracji;//maksymalna liczba iteracji
        public double SkalaRysowania;//skala mniejsza niż 100 spowoduje zmniejszenie rozdzielczości
        public bool JuliaMode;//przęłączanie trybu julli
        public bool RelativeJuliaPosition;//przełączanie między wyborem nowego c a modyfikacją starego
        public int WybranyWzór;//indeks wybranego wzoru z listy wzorów
        public List<string> Informacje;//zmienna przechowująca tekst do wypisania
        public bool TempResolution;
        public List<Wzór> ListaWzorów;
        public Gradient gradient;
        public Dictionary<string, ComplexNumber> Zmienne;
        public Stan()
        {
            PozFizMyszki = new(0, 0);
            PozLogMyszki = new Point[2] { new(0, 0), new(0, 0) };
            Zmienne = new() { { "C", new(0.3305, -0.041) } };
            Kamera = new(new(-2, -2), new(2, 2));
            MaksIteracji = 20;
            SkalaRysowania = 100;
            JuliaMode = false;
            RelativeJuliaPosition = false;
            WybranyWzór = 0;
            Informacje = new(new string[100]);
            TempResolution = true;
            gradient = new(new(100 / MathF.PI, 50 / MathF.PI, 0 / MathF.PI), new(30.72f, 10.24f, 51.2f), 230, 0);
            ListaWzorów = new()
            {
                new("Mandelbrott", "z*z+c"),
                new("Płonący statek", "abs(z)^2+c"),
                new("Tricorn", "spr(z)^2+c"),
                new("Pentakl", "z*z+c*i^(0-2)"),
                new("własny", "z*z+c")
            };
        }
    }
}