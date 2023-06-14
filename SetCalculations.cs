using System.Windows;
using System;
using System.Windows.Controls;
using static System.Math;
using System.Windows.Input;
using System.Collections.Generic;
using System.Diagnostics;

namespace ReImagine
{
    public class SetCalculations//klasa zajmująca się renderingiem obrazu
    {
        public Point min, max;
        public ComplexNumber C = new(0, 0);
        public bool JuliaMode = false;
        readonly IntegralPoint Rozdzielczość;
        readonly Point[,] PointMatrix;               //Punkty na których przeprowadzane są operacje
        public double[,] DepthMatrix;      //macierz przechowująca momenty ucieczki punktów
        public int CurrentDepth = 0;
        private MathProcessing.Node? Równanie = null;
        public SetCalculations(int ResolutionX, int ResolutionY, ComplexNumber C, Range<Point> Size)
        {
            min = Size.min;
            max = Size.max;
            Rozdzielczość = new(Abs(ResolutionX), Abs(ResolutionY));
            PointMatrix = new Point[Rozdzielczość.x, Rozdzielczość.y];
            DepthMatrix = new double[Rozdzielczość.x, Rozdzielczość.y];
            this.C = C;
            PopulateMatrix();
        }
        public void Iteration(int iterations) //wykonuje test ucieczki na macierzy punktów
        {
            var main = Application.Current.MainWindow as MainWindow;
            if (main is not null)
            {
                (List<string> tokeny, List<string> typy) = MathProcessing.Tokenizer(main.sets.ZwróćWzór());
                Równanie = MathProcessing.TreeBuilder(tokeny, typy);

                Debug.WriteLine(Równanie);
                int x = Rozdzielczość.x, y = Rozdzielczość.y, k;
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
                            while (!EscapeCheck(Z) && k++ < iterations) Z = main.sets.Równanie(new ComplexNumber[] { Z, C, P, K });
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
                            //C = new(PointMatrix[i, j]);
                            //Z = new(0, 0);
                            k = 0;
                            Argumenty["C"] = new(PointMatrix[i, j]);
                            Argumenty["Z"] = new(0,0);
                            //while (!EscapeCheck(Z) && k++ < iterations) Z = main.sets.Równanie(new ComplexNumber[] { Z, C, P, K});
                            while (!EscapeCheck(Argumenty["Z"]) && k++ < iterations) Argumenty["Z"] = new(MathProcessing.TreeParser(Równanie, true, Argumenty));
                            DepthMatrix[i, j] = (k <= iterations) ? k : -1;
                        }
                    }
                }
            }
        }

        //oblicza kolejną pozycję punktu używając predefiniowanego wzoru

        static bool EscapeCheck(ComplexNumber z) => (z.Re * z.Re + z.Im * z.Im) > 4;//sprawdza ,czy punkt ucieka poza granicę

        void PopulateMatrix() //tworzy początkową macierz punktów
        {
            Point delta = new((max.x - min.x) / Rozdzielczość.x, (max.y - min.y) / Rozdzielczość.y);//delta is used to move from min to max
            for (int i = 0; i < Rozdzielczość.x; i++)
            {
                for (int j = 0; j < Rozdzielczość.y; j++) PointMatrix[i, j] = new(min.x + delta.x * i, min.y + delta.y * j);
            }
        }
    }
}