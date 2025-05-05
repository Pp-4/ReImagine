using ReImagine.Obiekty;
using ReImAv.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

namespace ReImAv.Models
{
    internal class ObliczanieMetodąKompilacji
    {

        internal bool JuliaMode = false;
        internal Kamera Kamera;
        internal IntegralPoint Rozdzielczość;
        public Point Akumulator = new();
        internal Point[,] DaneWejściowe;      //początkowy zestaw danych
        internal Point[,] DaneOperacyjne;     //dane ,na których przeprowadzane są operacje
        public double[,]? DaneWyjściowe;      //macierz przechowująca ilość iteracji ,po których punkt uciekł, -1 oznacza brak ucieczki
        public int MaksimumIteracji = 50;    //po ilu iteracji program ma się poddać ze sprawdzaniem ucieczki dla danego punktu  
        public ParserWyrażeń.Parser parser;   //obiekt parsująco-kompilująco-obliczający PKO
        private dynamic? SkompilowanaFunkcja; //skompilowana funkcja do uruchomienia
        readonly Dictionary<string, ComplexNumber>? zmienne;         //zmienne przekazane do równania
        private Point delta = new();
        internal Point[,]? MacierzPozioma, MacierzPionowa;
        bool WymaganaZmianaKontekstu = false; //ta zmienna dyktuje czy wymagane jest rozładowanie poprzedniego jądra
        readonly bool debugowanie = false;
        readonly MainWindowVM uchwytOkna;
        internal ObliczanieMetodąKompilacji(MainWindowVM okno, Kamera kamera, IntegralPoint rozdzielczość, Dictionary<string, ComplexNumber>? zmienne = null)
        {
            Kamera = kamera;
            Rozdzielczość = rozdzielczość;
            parser = new();
            DaneWejściowe = new Point[Rozdzielczość.X, Rozdzielczość.Y];
            DaneWyjściowe = new double[Rozdzielczość.X, Rozdzielczość.Y];
            uchwytOkna = okno;
            InicjalizaciaMacierzyPunktów();
            DaneOperacyjne = DaneWejściowe;
            if (zmienne is not null) this.zmienne = zmienne;
        }
        internal void PrzygotujRównanie(string? równanie = null)
        {
            if (równanie is not null || parser.TekstRównaia() is not null)
            {
                if (parser.TekstRównaia() is null || parser.TekstRównaia() != równanie)
                {
                    WymaganaZmianaKontekstu = parser.TekstRównaia() is not null && parser.TekstRównaia() != równanie;
                    parser.UstawRównanie(równanie);
                    parser.debug = true;
                    parser.TokenizujTekst();
                    parser.BudujDrzewo();
                    parser.TwórzJądro();
                    parser.TwórzOtoczkę();
                    UtwórzZmienne(parser.zmienne);
                    if (WymaganaZmianaKontekstu) SkompilowanaFunkcja = null;
                    Assembly assembly = parser.KompilujRównanie(true);
                    Type? Klasa = assembly.GetType("ParserWyrażeń.Jądro", true, true);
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
        internal void ObliczRównanie(Dictionary<string, ComplexNumber> zmienne, bool julia = false)
        {

            if (Kamera.Przesunięto && DaneWyjściowe is not null)
            {
                Point RozmiarFiz = Kamera.FizMinMax.Max - Kamera.FizMinMax.Min;
                Point RozmiarLog = Kamera.MinMax.Max - Kamera.MinMax.Min;
                Point RozdzLok = new(DaneWyjściowe.GetLength(0), DaneWyjściowe.GetLength(1));
                Akumulator += Kamera.Delta * RozmiarFiz / RozmiarLog * (RozdzLok / RozmiarFiz);
                //Akumulator += Kamera.Delta * RozmiarFiz * RozmiarFiz / (RozmiarLog * RozdzLok);//mnożenie jest szybsze od dzielenia
                DaneWejściowe = MacierzPunktów(Kamera.MinMax, Rozdzielczość);
                int x1 = DaneWejściowe.GetLength(0), y1 = DaneWejściowe.GetLength(1);
                //usuwanie niewidowcznych regionów i renderowanie nowych
                int przesX = 0;
                if (Akumulator.x > 1 || Akumulator.x < -1)
                {
                    DaneWyjściowe = PrzesuńKolumny(DaneWyjściowe, (int)-Akumulator.x);
                    int x = (int)Math.Floor(Math.Abs(Akumulator.x));
                    Range<Point> zakres = Akumulator.x > 1
                        ? new(DaneWejściowe[x1 - x, 0], DaneWejściowe[x1 - x, 0] - new Point(0, delta.x * Akumulator.x))
                        : new(DaneWejściowe[0, 0], DaneWejściowe[0, 0] + new Point(0, delta.x * Akumulator.x));
                    MacierzPionowa = MacierzPunktów(zakres, new(x, DaneWyjściowe.GetLength(1)));
                    double[,] WynikPionowy = new double[MacierzPionowa.GetLength(0), MacierzPionowa.GetLength(1)];
                    WłaściweObliczenia(zmienne, julia, ref MacierzPionowa, ref WynikPionowy);
                    WstawKolumny(ref WynikPionowy, ref DaneWyjściowe, (int)-Akumulator.x);
                    przesX = (int)-Akumulator.x;
                    Akumulator.x %= Akumulator.x > 1 ? 1 : -1;
                }
                //przesuanie x i y działa na przecinającym się obszarze 
                //przesunięcie y musi wziąc pod uwagę przesunięcie x
                if (Akumulator.y > 1 || Akumulator.y < -1)
                {
                    DaneWyjściowe = PrzesuńWiersze(DaneWyjściowe, (int)-Akumulator.y);
                    int y = (int)Math.Floor(Math.Abs(Akumulator.y));
                    Range<Point> zakres = Akumulator.y > 1
                        ? new(DaneWejściowe[0, y1 - y], DaneWejściowe[0, y1 - y] - new Point(delta.y * Akumulator.y, 0))
                        : new(DaneWejściowe[0, 0], DaneWejściowe[0, 0] + new Point(delta.y * Akumulator.y, 0));
                    MacierzPozioma = MacierzPunktów(zakres, new(DaneWyjściowe.GetLength(0), y));
                    double[,] WynikPoziomy = new double[MacierzPozioma.GetLength(0), MacierzPozioma.GetLength(1)];
                    WłaściweObliczenia(zmienne, julia, ref MacierzPozioma, ref WynikPoziomy);
                    WstawWiersze(ref WynikPoziomy, ref DaneWyjściowe, (int)-Akumulator.y, przesX);
                    przesX = 0;
                    Akumulator.y %= Akumulator.y > 1 ? 1 : -1;
                }
                Kamera.Delta = new();
                Kamera.Przesunięto = false;
            }
            else
            {
                AktualizacjaStanu();
                WłaściweObliczenia(zmienne, julia, ref DaneOperacyjne, ref DaneWyjściowe);
            }
        }
        /// <summary>
        /// Przesuwa macierz wejściową o Y wierszy
        /// </summary>
        /// <param name="macierz">macierz wejściowa</param>
        /// <param name="ShiftY">o ile wierszy przesunąć</param>
        /// <returns>macierz z przesuniętymi wierszami</returns>
        private static T[,] PrzesuńKolumny<T>(T[,] macierz, int ShiftY)
        {
            if (ShiftY == 0) return macierz;
            int x = macierz.GetLength(0), y = macierz.GetLength(1);
            T[,] output = new T[x, y];
            if (ShiftY > 0) Array.Copy(macierz, 0, output, ShiftY * y, y * (x - ShiftY));
            else if (ShiftY < 0) Array.Copy(macierz, -ShiftY * y, output, 0, y * (x + ShiftY));
            return output;
        }
        /// <summary>
        /// Przesuwa macierz wejściową o X kolumn
        /// </summary>
        /// <param name="macierz">macierz wejściowa</param>
        /// <param name="ShiftX">o ile kolumn przesunąć</param>
        /// <returns>macierz z przesuniętymi kolumnami</returns>
        private static T[,] PrzesuńWiersze<T>(T[,] macierz, int ShiftX)
        {
            if (ShiftX == 0) return macierz;
            int x = macierz.GetLength(0), y = macierz.GetLength(1);
            T[,] output = new T[x, y];
            if (ShiftX > 0) for (int i = 0; i < x; i++) Array.Copy(macierz, i * y, output, i * y + ShiftX, y - ShiftX);
            else if (ShiftX < 0) for (int i = 0; i < x; i++) Array.Copy(macierz, i * y - ShiftX, output, i * y, y + ShiftX);
            return output;
        }
        private static void WstawKolumny<T>(ref T[,] macierzŹródłowa, ref T[,] macierzDocelowa, int ShiftX)
        {
            if (ShiftX != 0)
            {
                int x = macierzŹródłowa.GetLength(0), x2 = macierzDocelowa.GetLength(0), y = macierzDocelowa.GetLength(1);
                int mod1 = ShiftX > 0 ? 0 : (x2 + ShiftX) * y;
                Array.Copy(macierzŹródłowa, 0, macierzDocelowa, mod1, y * x);
                //if (ShiftX > 0) Array.Copy(macierzŹródłowa, 0, macierzDocelowa, 0, y * x);
                //else if (ShiftX < 0) Array.Copy(macierzŹródłowa, 0, macierzDocelowa, (x2 + ShiftX) * y, y * x);
            }
        }
        private static void WstawWiersze<T>(ref T[,] macierzŹródłowa, ref T[,] macierzDocelowa, int ShiftY, int ShiftX)
        {
            if (ShiftY != 0)
            {
                int y = macierzŹródłowa.GetLength(1), y2 = macierzDocelowa.GetLength(1), x = macierzDocelowa.GetLength(0);
                int mod1 = ShiftY > 0 ? 0 : 1;
                int mod2 = ShiftY > 0 ? 0 : y;
                //int mod3 = ShiftX > 0 ? ShiftX : y2 + ShiftX;
                //bool kierunek = ShiftX > 0;
                for (int i = 0; i < x; i++)
                {
                    //if ((kierunek && i < mod3) || (!kierunek && i > mod3)) Array.Copy(macierzŹródłowa, i * y, macierzDocelowa, (i + mod1) * y2 - mod2 + ShiftX, y);
                    Array.Copy(macierzŹródłowa, i * y, macierzDocelowa, (i + mod1) * y2 - mod2, y);
                }
                //if (ShiftX > 0) for (int i = 0; i < x; i++) Array.Copy(macierzŹródłowa, i * y, macierzDocelowa, i * y2, y);
                //else if (ShiftX < 0) for (int i = 0; i < x; i++) Array.Copy(macierzŹródłowa, i * y, macierzDocelowa, (i + 1) * y2 - y, y);
            }
        }
        private void WłaściweObliczenia(Dictionary<string, ComplexNumber> zmienne, bool julia, ref Point[,] macierzWejściowa, ref double[,] macierzWyjściowa)
        {
            if (SkompilowanaFunkcja is null) PrzygotujRównanie();
            if (SkompilowanaFunkcja is null) throw new Exception("Błąd kompilacji funkcji!");
            //if (MaksimumIteracji is null) throw new Exception("Nie podano liczby iteracji!");
            if (parser.zmienne is null) throw new Exception("Błąd uzyskania zmiennych!");
            if (macierzWejściowa is null || macierzWyjściowa is null) throw new Exception("Błąd magazynu danych!");
            foreach (string nazwaZmiennej in parser.zmienne.Keys)
            {
                if (zmienne.ContainsKey(nazwaZmiennej)) parser.zmienne[nazwaZmiennej] = zmienne[nazwaZmiennej];
                else UzyskajZmienne(nazwaZmiennej, ref zmienne);
            }
            //foreach (var para in parser.zmienne) parser.zmienne[para.Key] = zmienne[i++];
            try
            {
                if (debugowanie)
                {
                    ParserWyrażeń.Jądro2.Pętla(parser.zmienne, MaksimumIteracji, macierzWejściowa, macierzWyjściowa, julia);
                }
                else
                {
                    SkompilowanaFunkcja.Item1.Invoke(
                        SkompilowanaFunkcja.Item2, BindingFlags.InvokeMethod, Type.DefaultBinder, new object[] {
                            parser.zmienne, MaksimumIteracji, macierzWejściowa, macierzWyjściowa, julia }, null);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
        private void AktualizacjaStanu()
        {
            DaneWejściowe = new Point[Rozdzielczość.X, Rozdzielczość.Y];
            DaneWyjściowe = new double[Rozdzielczość.X, Rozdzielczość.Y];
            InicjalizaciaMacierzyPunktów();
            DaneOperacyjne = DaneWejściowe;
        }
        private void InicjalizaciaMacierzyPunktów() //tworzy początkową macierz punktów
        {
            delta = new((Kamera.MinMax.Max.x - Kamera.MinMax.Min.x) / Rozdzielczość.X, (Kamera.MinMax.Max.y - Kamera.MinMax.Min.y) / Rozdzielczość.Y);//delta is used to move from min to max
            for (int i = 0; i < Rozdzielczość.X; i++)
            {
                for (int j = 0; j < Rozdzielczość.Y; j++) DaneWejściowe[i, j] = new(Kamera.MinMax.Min.x + delta.x * i, Kamera.MinMax.Min.y + delta.y * j);
            }
        }
        private Point[,] MacierzPunktów(Range<Point> MinMax, IntegralPoint Rozdzielczość) //tworzy początkową macierz punktów
        {
            Point[,] macierz = new Point[Rozdzielczość.X, Rozdzielczość.Y];
            //Point delta = new((MinMax.Max.x - MinMax.Min.x) / Rozdzielczość.X, (MinMax.Max.y - MinMax.Min.y) / Rozdzielczość.Y);//delta is used to move from min to max
            for (int i = 0; i < Rozdzielczość.X; i++)
            {
                for (int j = 0; j < Rozdzielczość.Y; j++)
                {
                    macierz[i, j] = new(MinMax.Min.x + delta.x * i, MinMax.Min.y + delta.y * j);
                }
            }
            return macierz;
        }
        private void UtwórzZmienne(Dictionary<string, ComplexNumber> zmienne) => uchwytOkna.UtwórzPola(zmienne);
        private void UzyskajZmienne(string nazwaZmiennej, ref Dictionary<string, ComplexNumber> zmienne)
            => zmienne[nazwaZmiennej] = uchwytOkna.PrzekażWartośćPola(nazwaZmiennej);
    }
}