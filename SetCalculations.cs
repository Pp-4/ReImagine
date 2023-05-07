using static System.Math;

namespace ReImagine
{
    public class SetCalculations
    {
        public Point min = new(-2, -2), max = new(2, 2);
        public ComplexNumber C = new(0, 0);
        public bool juliaMode = false;
        IntegralPoint res;
        Point[,] PointMatrix;           //stores iterated coordinates
        public double[,] DepthMatrix;      //stores escape depth for each point <-this is important part that you want to do display after calling iteration function
        public int CurrentDepth = 0;
        public SetCalculations(int ResolutionX, int ResolutionY, ComplexNumber? C = null, Range<Point>? Size = null)
        {
            if (C is not null) this.C = C;
            if (Size is not null) {
                min = Size.min;
                max = Size.max;
            }
            res = new(Abs(ResolutionX), Abs(ResolutionY));
            PointMatrix = new Point[res.x, res.y];
            DepthMatrix = new double[res.x, res.y];
            PopulateMatrix();
        }

        public void Iteration(int iterations) //less accurate but faster
        {
            int x = res.x, y = res.y;
            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    DepthMatrix[i, j] = IterationHelp(iterations, new(PointMatrix[i, j]),new(0,0));
                }
            }
        }
        int IterationHelp(int iterations, ComplexNumber Z, ComplexNumber? P = null)
        {   //zwróć liczbę iteracji, po których punkt ucieka poza wyznaczony okrąg
            //jeżeli po wyznaczonej liczbie iteracji punkt nie uciekł zwróć -1
            if (!juliaMode)
            {
                C = Z;
                Z = new ComplexNumber(0, 0);
            }
            for (int i = 0; i <= iterations; i++)
            {
                if (FinalCheck(Z)) return i;
                Z = NextPoint(Z, C);
            }
            return -1;
        }
        static ComplexNumber NextPoint(ComplexNumber z, ComplexNumber c,ComplexNumber? p = null) => SetsExamples.ListaRównań[LastHope.WybranyWzór].Equation(z,c,p);
        //oblicza kolejną pozycję punktu używając predefiniowanego wzoru

        static bool FinalCheck(ComplexNumber z) => (z.Re*z.Re+z.Im*z.Im) > 4;
        //sprawdza ,czy punkt ucieka poza granicę
        void PopulateMatrix() //generates staring matrix
        {
            Point delta = new((max.x - min.x) / res.x, (max.y - min.y) / res.y);//delta is used to move from min to max

            for (int i = 0; i < res.x; i++)
            {
                for (int j = 0; j < res.y; j++) PointMatrix[i, j] = new(min.x + delta.x * i, min.y + delta.y * j);
            }
        }
    }
}