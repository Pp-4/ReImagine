using System.Windows;
using System;
using System.Windows.Controls;
using static System.Math;
using System.Windows.Input;
using System.Collections.Generic;
using System.Diagnostics;
using TerraFX.Interop.Windows;
using System.Reflection;

namespace ReImagine.ObliczanieKompilacją
{
    internal class ObliczanieMetodąKompilacji
    {

        internal bool JuliaMode = false;
        internal Range<Point> Kamera;
        internal IntegralPoint Rozdzielczość;
        internal Point[,] DaneWejściowe;      //początkowy zestaw danych
        internal Point[,] DaneOperacyjne;     //dane ,na których przeprowadzane są operacji
        public double[,]? DaneWyjściowe;      //macierz przechowująca ilość iteracji ,po których punkt uciekł, -1 oznacza brak ucieczki
        public int? MaksimumIteracji = 50;     //po ilu iteracji program ma się poddać ze sprawdzaniem ucieczki dla danego punktu  
        public Parser.Parser parser;          //obiekt parsująco-kompilująco-obliczający PKO
        private dynamic? SkompilowanaFunkcja; //skompilowana funkcja do uruchomienia
        List<ComplexNumber>? zmienne;         //zmienne przekazane do równania
        bool WymaganaZmianaKontekstu = false; //ta zmienna dyktuje czy wymagane jest rozładowanie poprzedniego jądra
        internal ObliczanieMetodąKompilacji(Range<Point> MinMax, IntegralPoint rozdzielczość, List<ComplexNumber>? zmienne = null)
        {
            Kamera = MinMax;
            Rozdzielczość = rozdzielczość;
            parser = new();
            DaneWejściowe = new Point[Rozdzielczość.X,Rozdzielczość.Y];
            DaneWyjściowe = new double[Rozdzielczość.X, Rozdzielczość.Y];
            InicjalizaciaMacierzyPunktów();
            DaneOperacyjne = DaneWejściowe;
            if (zmienne is not null) this.zmienne = zmienne;
        }
        internal void PrzygotujRównanie(string? równanie = null) {
            if (równanie is not null || parser.równanie is not null) {
                if (parser.równanie is null || parser.równanie != równanie) {
                    WymaganaZmianaKontekstu = parser.równanie is not null && parser.równanie != równanie;
                    parser.równanie = równanie;
                    parser.debug = true;
                    parser.TokenizujTekst();
                    parser.BudujDrzewo();
                    Debug.WriteLine(parser.TwórzJądro());
                    parser.TwórzOtoczkę();
                    if (WymaganaZmianaKontekstu) SkompilowanaFunkcja = null;
                    Assembly assembly = parser.KompilujRównanie(true);
                    Type? Klasa = assembly.GetType("ReImagine.NazwaKlasy", true, true);
                    if (Klasa is not null && Klasa.FullName is not null)
                    {
                        MethodInfo? Metoda = Klasa.GetMethod("Pętla", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                        var Instancja = assembly.CreateInstance(Klasa.FullName);
                        if (Instancja is not null && Metoda is not null)
                        {
                            SkompilowanaFunkcja = (Metoda, Instancja);
                        }
                    }
                }
            } 
            else throw new ArgumentException("Brak równania do przetworzenia !!");
        }
        internal dynamic? ObliczRównanie(List<ComplexNumber> zmienne,bool julia = false) {
            AktualizacjaStanu();
            if (SkompilowanaFunkcja is null) PrzygotujRównanie();
            if (SkompilowanaFunkcja is null) throw new Exception("Błąd kompilacji funkcji!");
            if (MaksimumIteracji is null) throw new Exception("Nie podano liczby iteracji!");
            if (parser.zmienne is null) throw new Exception("Błąd uzyskania zmiennych!");
            if (DaneWejściowe is null || DaneWyjściowe is null) throw new Exception("Błąd magazynu danych!");
            this.zmienne = zmienne;
            int i = 0;
            foreach (var para in parser.zmienne) parser.zmienne[para.Key] = zmienne[i++];
            return SkompilowanaFunkcja.Item1.Invoke(SkompilowanaFunkcja.Item2, BindingFlags.InvokeMethod, Type.DefaultBinder, new object[] { parser.zmienne, MaksimumIteracji, DaneOperacyjne, DaneWyjściowe, julia }, null);
        }
        private void AktualizacjaStanu() {
                DaneWejściowe = new Point[Rozdzielczość.X, Rozdzielczość.Y];
                DaneWyjściowe = new double[Rozdzielczość.X, Rozdzielczość.Y];
                InicjalizaciaMacierzyPunktów();
                DaneOperacyjne = DaneWejściowe;

        }
        private void InicjalizaciaMacierzyPunktów() //tworzy początkową macierz punktów
        {
            Point delta = new((Kamera.Max.x - Kamera.Min.x) / Rozdzielczość.X, (Kamera.Max.y - Kamera.Min.y) / Rozdzielczość.Y);//delta is used to move from min to max
            for (int i = 0; i < Rozdzielczość.X; i++)
            {
                for (int j = 0; j < Rozdzielczość.Y; j++) DaneWejściowe[i, j] = new(Kamera.Min.x + delta.x * i, Kamera.Min.y + delta.y * j);
            }
        }
    }
}