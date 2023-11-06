using System.Windows;
using System;
using System.Windows.Controls;
using static System.Math;
using System.Windows.Input;
using System.Collections.Generic;
using System.Diagnostics;
using TerraFX.Interop.Windows;

namespace ReImagine
{
    public class SetCalculations//klasa obliczająca zbiór
    {//przy tworzeniu kolejnych obliczeń wykorzystywana jest ta sama instancja
     //1000
        public Point min, max;
        public ComplexNumber C = new(0, 0);
        public bool JuliaMode = false;
        readonly IntegralPoint Rozdzielczość;
        readonly Point[,,] KrokowaMacierzPunktów; //3 wymiarowa macierz przechowująca obecny oraz 2 poprzednie stany obliczeń zbioru
        readonly Point[,] PointMatrix;               //Punkty na których przeprowadzane są operacje
        public double[,] DepthMatrix;      //macierz przechowująca momenty ucieczki punktów
        public int MaxDepth = 0;
        private MathProcessing.Node? Równanie = null;
        public SetCalculations(int ResolutionX, int ResolutionY, ComplexNumber C, Range<Point> Size)
        {
            min = Size.Min;
            max = Size.Max;
            Rozdzielczość = new(Abs(ResolutionX), Abs(ResolutionY));
            PointMatrix = new Point[Rozdzielczość.X, Rozdzielczość.Y];
            DepthMatrix = new double[Rozdzielczość.X, Rozdzielczość.Y];
            this.C = C;
            InicjalizaciaMacierzyPunktów();
        }
        public void UstawDomyślne() { }
        public void PrzywróćDoDomyślnych() { }
        public void Iteration(int iterations) //wykonuje test ucieczki na macierzy punktów
        {
            var main = Application.Current.MainWindow as MainWindow;
            if (main is not null)
            {
                (List<string> tokeny, List<string> typy) = MathProcessing.Tokenizer(main.sets.ZwróćWzór());
                Równanie = MathProcessing.TreeBuilder(tokeny, typy);

                Debug.WriteLine(Równanie);
                int x = Rozdzielczość.X, y = Rozdzielczość.Y, k;
                ComplexNumber Z = new(0,0), P = new(0, 0), K = new(0, 0);
                if (FieldsKeys.Pola.ContainsKey("P")) P.Re = FieldsKeys.Pola["P"];
                if (FieldsKeys.Pola.ContainsKey("K")) K.Re = FieldsKeys.Pola["K"];
                Dictionary<string, ComplexNumber> Argumenty = new() { { "Z", Z }, { "C", C }, { "P", P }, { "K", K } };
                //var wynik = MathProcessing.TreeParser(Równanie, true, null);

                if (JuliaMode)
                {
                    for (int i = 0; i < x; i++)
                    {
                        for (int j = 0; j < y; j++)
                        {
                            Z = new(PointMatrix[i, j]);
                            k = 0;
                            while (!TestUcieczkiPunktu(Z) && k++ < iterations) Z = main.sets.Równanie(new ComplexNumber[] { Z, C, P, K });
                            DepthMatrix[i, j] = (k <= iterations) ? k : -1;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < x; i++)
                    {
                        for (int j = 0; j < y; j++)
                        {    
                            C = new(PointMatrix[i, j]);
                            Z = new(0, 0);
                            k = 0;
                            //Argumenty["C"] = new(PointMatrix[i, j]);
                            //Argumenty["Z"] = new(0,0);
                            while (!TestUcieczkiPunktu(Z) && k++ < iterations) Z = main.sets.Równanie(new ComplexNumber[] { Z, C, P, K});
                            //while (!EscapeCheck(Argumenty["Z"]) && k++ < iterations) Argumenty["Z"] = new(MathProcessing.TreeParser(Równanie, true, Argumenty));
                            DepthMatrix[i, j] = (k <= iterations) ? k : -1;
                        }
                    }
                }
            }
        }

        //oblicza kolejną pozycję punktu używając predefiniowanego wzoru

        internal bool TestUcieczkiPunktu(ComplexNumber a) => (a.Re * a.Re + a.Im * a.Im) > 4;//sprawdza ,czy punkt ucieka poza granicę

        internal void InicjalizaciaMacierzyPunktów() //tworzy początkową macierz punktów
        {
            Point delta = new((max.x - min.x) / Rozdzielczość.X, (max.y - min.y) / Rozdzielczość.Y);//delta is used to move from min to max
            for (int i = 0; i < Rozdzielczość.X; i++)
            {
                for (int j = 0; j < Rozdzielczość.Y; j++) PointMatrix[i, j] = new(min.x + delta.x * i, min.y + delta.y * j);
            }
        }
    }
    class ObliczeniaWzoru(MathProcessing.Node Równanie, IntegralPoint Rozmiar, Range<Point> MinMax, ComplexNumber C)
    {
        readonly MathProcessing.Node Równanie = Równanie;//lista obliczeń do wykonania na każdym punkcie
        readonly IntegralPoint Rozdzielczość = Rozmiar;//rozmiar macierzy
        readonly Point min = MinMax.Min;//punkt w lewym dolnym rogu macierzy
        readonly Point max = MinMax.Max;//punkt w prawym górnym rogu macierzy
        readonly ComplexNumber C = C;
        List<Point[,]> ListaStanówObliczeń = new();//przechowuje n(3) ostatnich stanów obliczeń - potrzebne jeżeli wzór odwołuje się do poprzednich wyników
        double[,] MacierzTempaUcieczki = new double[Rozmiar.X, Rozmiar.Y];//przechowuje wyniki o tempie ucieczki każdego z punktów

        public void Krok() //wykonuje pojedyńczą iterację na całej macierzy
        { //dla każdego punktu wykonywana jest operacja z drzewa operacji, po iterowaniu przez całą macierz uruchamiana jest kolejna operacja

        }
        public void Ucieczka()//wykonuje max iteracji na pojedyńczym punkcie
        { //dla każdego punktu uruchamiane jest od razu całę drzewo operacji

        }
        internal static bool TestUcieczkiPunktu(Point a) => (a.x * a.x + a.y * a.y) > 4;//sprawdza ,czy punkt ucieka poza granicę
        internal void InicjalizaciaMacierzyPunktów() //tworzy początkową macierz punktów
        {
            ListaStanówObliczeń.Clear();//kasuje poprzednie stany
            Point[,] MacierzTymczasowa = new Point[Rozdzielczość.X, Rozdzielczość.Y];
            Point delta = new((max.x - min.x) / Rozdzielczość.X, (max.y - min.y) / Rozdzielczość.Y);//ustala odlgłość między punktami
            for (int i = 0; i < Rozdzielczość.X; i++)//dwu-wymiarowy linspace
            {
                for (int j = 0; j < Rozdzielczość.Y; j++) MacierzTymczasowa[i, j] = new(min.x + delta.x * i, min.y + delta.y * j);
            }
            ListaStanówObliczeń.Add(MacierzTymczasowa);//wynik dodany z do listy
        }
    }

}