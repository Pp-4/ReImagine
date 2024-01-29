using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static System.Threading.Tasks.Parallel;
using System.Diagnostics;
using ReImagine.Obiekty;
using ComplexMath;
using ILGPU;
using ILGPU.Runtime;
namespace ParserWyrażeń
{
    public partial class Jądro2
    {
        public static int Iteracja(ComplexNumber Z, ComplexNumber C, int ilośćIteracji)
        {
            int iteracje = 0;
            while (iteracje < ilośćIteracji)
            {
                ComplexNumber l0 = Z;
                ComplexNumber p0 = l0 * l0;
                ComplexNumber l1 = C;
                ComplexNumber output = p0 + l1;

                Z = output;
                iteracje++;
                if (Z.Moduł() > 4) return iteracje;
            }
            return -1;
        }
        public static void Pętla(Dictionary<string, ComplexNumber> słownikZmiennych, int ilośćIteracji, Point[,]? macierzPunktów, double[,] czasyUcieczki, bool trybJulii)
        {
            if (macierzPunktów is not null)
            {
                int szerokość = macierzPunktów.GetLength(0);
                int wysokość = macierzPunktów.GetLength(1);
                foreach (var element in słownikZmiennych) Debug.WriteLine($"{element.Key} {element.Value}");

                Context context = Context.CreateDefault();
                Accelerator accelerator = context.GetPreferredDevice(preferCPU: false).CreateAccelerator(context);

                ComplexNumber Z, C;
                C = słownikZmiennych["C"];

                if (trybJulii)
                {
                    C = słownikZmiennych["C"];
                    Parallel.For(0, szerokość, i =>
                    {
                        Parallel.For(0, wysokość, j =>
                        {
                            czasyUcieczki[i, j] = Iteracja((ComplexNumber)macierzPunktów[i, j], C, ilośćIteracji);
                        });
                    });
                }
                else
                {
                    Z = new(0, 0);
                    Parallel.For(0, szerokość, i =>
                    {
                        Parallel.For(0, wysokość, j =>
                        {
                            czasyUcieczki[i, j] = Iteracja(Z, (ComplexNumber)macierzPunktów[i, j], ilośćIteracji);
                        });
                    });
                }
                accelerator.Dispose();
                context.Dispose();
            }
        }
    }
}