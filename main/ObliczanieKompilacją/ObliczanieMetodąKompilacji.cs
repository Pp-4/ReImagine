using System;
using System.Collections.Generic;
using System.Reflection;
using ReImagine.Obiekty;
using TerraFX.Interop.Gdiplus;

namespace ReImagine.ObliczanieKompilacją
{
    internal class ObliczanieMetodąKompilacji
    {

        internal bool JuliaMode = false;
        internal Kamera Kamera;
        internal IntegralPoint Rozdzielczość;
        public Point Akumulator = new();
        private Point ŁącznyAkumulator = new();
        internal Point[,] DaneWejściowe;      //początkowy zestaw danych
        internal Point[,] DaneOperacyjne;     //dane ,na których przeprowadzane są operacje
        public double[,]? DaneWyjściowe;      //macierz przechowująca ilość iteracji ,po których punkt uciekł, -1 oznacza brak ucieczki
        public int? MaksimumIteracji = 50;    //po ilu iteracji program ma się poddać ze sprawdzaniem ucieczki dla danego punktu  
        public ParserWyrażeń.Parser parser;   //obiekt parsująco-kompilująco-obliczający PKO
        private dynamic? SkompilowanaFunkcja; //skompilowana funkcja do uruchomienia
        List<ComplexNumber>? zmienne;         //zmienne przekazane do równania
        private Point delta = new();
        internal Point[,]? MacierzPozioma, MacierzPionowa;
        bool WymaganaZmianaKontekstu = false; //ta zmienna dyktuje czy wymagane jest rozładowanie poprzedniego jądra
        internal ObliczanieMetodąKompilacji(Kamera kamera, IntegralPoint rozdzielczość, List<ComplexNumber>? zmienne = null)
        {
            Kamera = kamera;
            Rozdzielczość = rozdzielczość;
            parser = new();
            DaneWejściowe = new Point[Rozdzielczość.X, Rozdzielczość.Y];
            DaneWyjściowe = new double[Rozdzielczość.X, Rozdzielczość.Y];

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
                    if (WymaganaZmianaKontekstu) SkompilowanaFunkcja = null;
                    Assembly assembly = parser.KompilujRównanie(true);
                    Type? Klasa = assembly.GetType("ParserWyrażeń.NazwaKlasy", true, true);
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
        internal dynamic? ObliczRównanie(List<ComplexNumber> zmienne, bool julia = false)
        {

            if (Kamera.Przesunięto && DaneWyjściowe is not null)
            {
                Point RozmiarFiz = Kamera.FizMinMax.Max - Kamera.FizMinMax.Min;
                Point RozmiarLog = Kamera.MinMax.Max - Kamera.MinMax.Min;
                Point RozdzLok = new(DaneWyjściowe.GetLength(0), DaneWyjściowe.GetLength(1));
                Akumulator += Kamera.Delta * RozmiarFiz / RozmiarLog * (RozdzLok / RozmiarFiz);

                //usuwanie niewidowcznych regionów
                if (Akumulator.x > 1 || Akumulator.x < -1)
                {
                    DaneWyjściowe = PrzesuńPionowo(DaneWyjściowe, (int)-Akumulator.x);
                    int x = (int)Math.Floor(Math.Abs(Akumulator.x));
                    ŁącznyAkumulator.x += x;
                    Range<Point> zakres = new(new(),new());
                    if (Akumulator.x > 1) zakres = new(DaneWejściowe[0, x - 1], DaneWejściowe[0, x - 1] + new Point(0, delta.x * ŁącznyAkumulator.x));
                    else if (Akumulator.x < -1) zakres = new(DaneWejściowe[0, x - 1], DaneWejściowe[0, x - 1] + new Point(0, delta.x * ŁącznyAkumulator.x));
                    MacierzPionowa = MacierzPunktów(zakres, new(x, DaneWyjściowe.GetLength(1)));
                    double[,] WynikPionowy = new double[MacierzPionowa.GetLength(0), MacierzPionowa.GetLength(1)];
                    WłaściweObliczenia(zmienne, julia, ref MacierzPionowa, ref WynikPionowy);
                    WstawPionowo(ref WynikPionowy, ref DaneWyjściowe, (int)-Akumulator.x);
                    Akumulator.x %= Akumulator.x > 1 ? 1 : -1;
                }
                if (Akumulator.y > 1 || Akumulator.y < -1)
                {
                    DaneWyjściowe = PrzesuńPoziomo(DaneWyjściowe, (int)-Akumulator.y);
                    int y = (int)Math.Floor(Math.Abs(Akumulator.y));
                    MacierzPozioma = MacierzPunktów(new(new(), new()), new(DaneWyjściowe.GetLength(0), y));
                    double[,] WynikPoziomy = new double[MacierzPozioma.GetLength(0), MacierzPozioma.GetLength(1)];
                    WłaściweObliczenia(zmienne, julia, ref MacierzPozioma, ref WynikPoziomy);
                    WstawPoziomo(ref WynikPoziomy, ref DaneWyjściowe, (int)-Akumulator.y);
                    Akumulator.y %= Akumulator.y > 1 ? 1 : -1;
                }
                //TODO
                //rzeczy związane z gnerowaniem nowych danych w miejsce poprzednich, już usuniętych
                Kamera.Delta = new();
                Kamera.Przesunięto = false;
                return null;
            }
            else
            {
                AktualizacjaStanu();
                return WłaściweObliczenia(zmienne, julia, ref DaneOperacyjne, ref DaneWyjściowe);
            }
        }
        private dynamic? WłaściweObliczenia(List<ComplexNumber> zmienne, bool julia, ref Point[,] macierzWejściowa, ref double[,] macierzWyjściowa)
        {
            if (SkompilowanaFunkcja is null) PrzygotujRównanie();
            if (SkompilowanaFunkcja is null) throw new Exception("Błąd kompilacji funkcji!");
            if (MaksimumIteracji is null) throw new Exception("Nie podano liczby iteracji!");
            if (parser.zmienne is null) throw new Exception("Błąd uzyskania zmiennych!");
            if (macierzWejściowa is null || macierzWyjściowa is null) throw new Exception("Błąd magazynu danych!");
            zmienne.Add(new(0, 0));//Z
            this.zmienne = zmienne;
            int i = 0;
            foreach (var para in parser.zmienne) parser.zmienne[para.Key] = zmienne[i++];
            return SkompilowanaFunkcja.Item1.Invoke(SkompilowanaFunkcja.Item2, BindingFlags.InvokeMethod, Type.DefaultBinder, new object[] { parser.zmienne, MaksimumIteracji, macierzWejściowa, macierzWyjściowa, julia }, null);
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
        /// <summary>
        /// Przesuwa macierz wejściową o Y wierszy
        /// </summary>
        /// <param name="macierz">macierz wejściowa</param>
        /// <param name="ShiftY">o ile wierszy przesunąć</param>
        /// <returns>macierz z przesuniętymi wierszami</returns>
        private static T[,] PrzesuńPionowo<T>(T[,] macierz, int ShiftY)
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
        private static T[,] PrzesuńPoziomo<T>(T[,] macierz, int ShiftX)
        {
            if (ShiftX == 0) return macierz;
            int x = macierz.GetLength(0), y = macierz.GetLength(1);
            T[,] output = new T[x, y];
            if (ShiftX > 0) for (int i = 0; i < x; i++) Array.Copy(macierz, i * y, output, i * y + ShiftX, y - ShiftX);
            else if (ShiftX < 0) for (int i = 0; i < x; i++) Array.Copy(macierz, i * y - ShiftX, output, i * y, y + ShiftX);
            return output;
        }
        private static void WstawPionowo<T>(ref T[,] macierzŹródłowa, ref T[,] macierzDocelowa, int ShiftY)
        {
            if (ShiftY != 0)
            {
                int x = macierzŹródłowa.GetLength(0),x2=macierzDocelowa.GetLength(0), y = macierzDocelowa.GetLength(1);
                if (ShiftY > 0) Array.Copy(macierzŹródłowa, 0, macierzDocelowa, 0, x * y);
                else if (ShiftY < 0) Array.Copy(macierzŹródłowa, 0, macierzDocelowa, (x2+ShiftY) * y, x * y);
            }
        }
        private static void WstawPoziomo<T>(ref T[,] macierzŹródłowa, ref T[,] macierzDocelowa, int ShiftX)
        {
            if (ShiftX != 0)
            {
                int y = macierzŹródłowa.GetLength(1), y2 = macierzDocelowa.GetLength(1), x = macierzDocelowa.GetLength(0);
                if (ShiftX > 0) for (int i = 0; i < x; i++) Array.Copy(macierzŹródłowa, i * y, macierzDocelowa, i * y + ShiftX, y - ShiftX);
                else if (ShiftX < 0) for (int i = 0; i < x; i++) Array.Copy(macierzŹródłowa, i * y - ShiftX, macierzDocelowa, i * y, y + ShiftX);
            }
        }
    }
}