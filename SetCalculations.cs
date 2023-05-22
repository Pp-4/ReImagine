using System.Windows.Controls;
using static System.Math;

namespace ReImagine
{
    public class SetCalculations
    {
        public Point min, max;
        public ComplexNumber C = new(0, 0);
        public bool JuliaMode = false;
        IntegralPoint Rozdzielczość;
        Point[,] PointMatrix;               //Punkty na których przeprowadzane są operacje
        public double[,] DepthMatrix;      //macierz przechowująca momenty ucieczki punktów
        public int CurrentDepth = 0;
        public SetCalculations(int ResolutionX, int ResolutionY, ComplexNumber C, Range<Point> Size)
        {
            min = Size.min;
            max = Size.max;
            Rozdzielczość = new(Abs(ResolutionX), Abs(ResolutionY));
            PointMatrix = new Point[Rozdzielczość.x, Rozdzielczość.y];
            DepthMatrix = new double[Rozdzielczość.x, Rozdzielczość.y];
            PopulateMatrix();
        }
        public void CreatePanel(System.Windows.Controls.StackPanel content) {
            content.Children.Clear();
            Button myButton = new Button();
            myButton.Content = "Press me";
            content.Children.Add(myButton);
        }
        public void Iteration(int iterations) //wykonuje test ucieczki na macierzy punktów
        {
            int x = Rozdzielczość.x, y = Rozdzielczość.y;
            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    DepthMatrix[i, j] = EscapeTime(iterations, PointMatrix[i, j]);
                }
            }
        }
        int EscapeTime(int iterations, Point punkt)
        {   //zwróć liczbę iteracji, po których punkt ucieka poza wyznaczony obszar
            //jeżeli po wyznaczonej liczbie iteracji punkt nie uciekł zwróć -1
            ComplexNumber Z = new(punkt);
            if (!JuliaMode)
            {
                C = Z;
                Z = new ComplexNumber(0, 0);
            }
            for (int i = 0; i <= iterations; i++)
            {
                if (EscapeCheck(Z)) return i;
                Z = NextPoint(Z, C);
            }
            return -1;
        }
        static ComplexNumber NextPoint(ComplexNumber z, ComplexNumber c) => SetsExamples.ListaRównań[LastHope.WybranyWzór].Equation(z,c);
        //oblicza kolejną pozycję punktu używając predefiniowanego wzoru

        static bool EscapeCheck(ComplexNumber z) => (z.Re*z.Re+z.Im*z.Im) > 4;//sprawdza ,czy punkt ucieka poza granicę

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