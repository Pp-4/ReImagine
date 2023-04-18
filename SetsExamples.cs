using System;
using System.Collections.Generic;

namespace ReImagine
{
    public static class SetsExamples//predefiniowane funkcje do obliczeń
    {//zbiór julli nie jest tu obecny, ponieważ jest on modyfikacją innego zbioru, sam w zobie nie istnieje
     //najczęściej spotykany zbiór julli jest zbiorem dla zbioru mandelbrotta
        public class ZbiórZespolony
        {
            public readonly Func<ComplexNumber, ComplexNumber, ComplexNumber?, ComplexNumber> Equation;
            public readonly string Nazwa;
            public readonly string Opis;
            public readonly ComplexNumber C;
            public readonly ComplexNumber Min;
            public readonly ComplexNumber Max;
            public ZbiórZespolony(string Nazwa, ComplexNumber C, ComplexNumber Min, ComplexNumber Max, Func<ComplexNumber, ComplexNumber, ComplexNumber?, ComplexNumber> Equation, string Opis = "brak opisu")
            {
                this.Nazwa = Nazwa;
                this.C = C;
                this.Min = Min;
                this.Max = Max;
                this.Equation = Equation;
                this.Opis = Opis;
            }
        }
        public static List<ZbiórZespolony> ListaRównań = new List<ZbiórZespolony> {
            new ZbiórZespolony("Mandelbrott", new(0, 0),new(-2,-2),new(2,2), (ComplexNumber Z,ComplexNumber C,ComplexNumber? P) => Z * Z + C,                                       "Zbiór Mandelbrotta"),
            new ZbiórZespolony("Burning Ship", new(0, 0),new(-2,-2),new(2,2), (ComplexNumber Z,ComplexNumber C,ComplexNumber? P) => Math.Pow(Math.Abs(Z.Re) + Math.Abs(Z.Im), 2) + C,"Płonący statek"),
            new ZbiórZespolony("Multibrot3",  new(0, 0),new(-2,-2),new(2,2), (ComplexNumber Z,ComplexNumber C,ComplexNumber? P) => Z * Z * Z + C,                                   "brak opisu"),
            new ZbiórZespolony("Phoenix",     new(0, 0),new(-2,-2),new(2,2), (ComplexNumber Z,ComplexNumber C,ComplexNumber? P) => Z * Z + C + P * Z,                               "paulbourke.net/fractals/phoenix_julia/"),
            new ZbiórZespolony("Tricorn",     new(0, 0),new(-2,-2),new(2,2), (ComplexNumber Z,ComplexNumber C,ComplexNumber? P) => (Z * Z + C).Conjugate(),                         "insiders.intel.com/projects/fractal-tricorn-mandel-brot")
        };
    }
}