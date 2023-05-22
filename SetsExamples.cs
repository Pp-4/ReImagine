using ReImagine;
using System;
using System.Collections.Generic;

namespace ReImagine
{
    public static class SetsExamples//predefiniowane funkcje do obliczeń
    {//zbiór julli nie jest tu obecny, ponieważ jest on modyfikacją innego zbioru, sam w zobie nie istnieje
     //najczęściej spotykany zbiór julli jest zbiorem dla zbioru mandelbrotta
        public static List<ZbiórZespolony> ListaRównań = new List<ZbiórZespolony> {
            new ZbiórZespolony("Mandelbrot",  new(0, 0),new(-2,-2),new(2,2), (ComplexNumber Z,ComplexNumber C) => Z * Z + C,                       "Zbiór Mandelbrota"),
            new ZbiórZespolony("Burning Ship", new(0, 0),new(-2,-2),new(2,2), (ComplexNumber Z,ComplexNumber C) => Z.Absolute() * Z.Absolute() + C, "Płonący statek"),
            new ZbiórZespolony("Multibrot",   new(0, 0),new(-2,-2),new(2,2), (ComplexNumber Z,ComplexNumber C) => Z.Power(7) + C,                  "Zgeneralizowana wersja zbioru Mandelbrota"),
            new ZbiórZespolony("Phoenix",      new(0, 0),new(-2,-2),new(2,2), (ComplexNumber Z,ComplexNumber C) => Z * Z + C + 2 * Z,               "paulbourke.net/fractals/phoenix_julia/"),
            new ZbiórZespolony("Tricorn",      new(0, 0),new(-2,-2),new(2,2), (ComplexNumber Z,ComplexNumber C) => (Z * Z + C).Conjugate(),         "insiders.intel.com/projects/fractal-tricorn-mandel-brot")
        };
    }
    public class ZbiórZespolony
    {
        public readonly Func<ComplexNumber, ComplexNumber, ComplexNumber> Equation;
        public readonly string Nazwa;
        public readonly string Opis;
        public readonly ComplexNumber C;
        public readonly ComplexNumber Min;
        public readonly ComplexNumber Max;
        public ComplexNumber? P;
        public ZbiórZespolony(string Nazwa, ComplexNumber C, ComplexNumber Min, ComplexNumber Max, Func<ComplexNumber, ComplexNumber, ComplexNumber> Equation, string Opis = "brak opisu")
        {
            this.Nazwa = Nazwa;
            this.C = C;
            this.Min = Min;
            this.Max = Max;
            this.Equation = Equation;
            this.Opis = Opis;
        }
        public void Build() { 
        
        }
    }
}