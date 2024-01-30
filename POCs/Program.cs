using System.Runtime.CompilerServices;
using System.Xml;
///projekt do testowania konceptów
namespace POCs
{
    internal struct Punkt
    {
        public int x;
        public int y;

        public Punkt(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public override readonly string ToString() => $"{x},{y}";
    }

    internal class Program
    {
        static void Main()
        {
            var a = Test1(4,2);//4 kolumny y 2 wiersze x
            Punkt przesunięcie = new(-3,-1);
            PrintMatrix(a);
            Console.WriteLine();
            a = PrzesuńPionowo(a,przesunięcie.y);   
            PrintMatrix(a);
            Console.WriteLine();
            a = PrzesuńPoziomo(a, przesunięcie.x);
            PrintMatrix(a);

        }
        private static double[,] Test1(int y,int x)
        {
            int width = x, height = y;
            double[,] output = new double[width, height];
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++) output[i, j] = height*i+j+1;
            }
            return output;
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
        private static void PrintMatrix<T>(T[,] macierz) {
            for (int i = 0; i < macierz.GetLength(0); i++) {
                for (int j = 0; j < macierz.GetLength(1); j++) {
                    Console.Write($"{macierz[i, j]}  ");
                }
                Console.WriteLine();
            }
        }
    }
}