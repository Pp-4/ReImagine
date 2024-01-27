using System;
using System.Collections.Generic;
using System.Diagnostics;
using ReImagine.Obiekty;
using ComplexMath;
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
                //Debug.WriteLine(output);
                iteracje++;
                if (Z.Moduł() > 4) return iteracje;
                
            }
            return -1;
        }
        public static void Pętla(Dictionary<string, ComplexNumber> słownikZmiennych, int ilośćIteracji, Point[,]? macierzPunktów, double[,] czasyUcieczki, bool trybJulii)
        {
            if (macierzPunktów is not null)
            {
                //foreach (var element in słownikZmiennych) Debug.WriteLine($"{element.Key} {element.Value}");
                int szerokość = macierzPunktów.GetLength(0);
                int wysokość = macierzPunktów.GetLength(1);
                if (trybJulii)
                {
                    ComplexNumber C = słownikZmiennych["C"];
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
                    Parallel.For(0, szerokość, i =>
                    {
                        Parallel.For(0, wysokość, j =>
                        {
                            czasyUcieczki[i, j] = Iteracja(new(0, 0), (ComplexNumber)macierzPunktów[i, j], ilośćIteracji);
                        });
                    });
                }
            }
        }
    }
}