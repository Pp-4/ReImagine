using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;

namespace ReImagine.Parser
{
    internal static class Przykład
    {
        internal static void PrzykładKompilacji()
        {
            List<ComplexNumber> zmienne = new() { new(4, 4), new(0.5, 0.5), new(1, 1), new(3, 3) };
            Point[,] daneWejściowe = new Point[3, 3] { { new(0, 0), new(1, 1), new(2, 2) }, { new(0, 1), new(1, 2), new(2, 0) }, { new(1, 0), new(2, 1), new(0, 2) } };
            double[,] daneWyjściowe = new double[3, 3];
            int iteracje = 1;
            Parser a = new() { równanie = "Z*Z+C+D" };
            a.TokenizujTekst();
            a.BudujDrzewo();
            a.TwórzJądro();
            a.TwórzOtoczkę();
            int i = 0;
            if (a.zmienne is not null)
            {
                foreach (var para in a.zmienne) a.zmienne[para.Key] = zmienne[i++];
                Assembly assembly = a.KompilujRównanie();
                Type? Klasa = assembly.GetType("ReImagine.NazwaKlasy", true, true);
                if (Klasa is not null && Klasa.FullName is not null)
                {
                    MethodInfo? Metoda = Klasa.GetMethod("Pętla", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                    var Instancja = assembly.CreateInstance(Klasa.FullName);
                    if (Instancja is not null && Metoda is not null)
                    {
                        var SkompilowanaFunkcja = (Metoda, Instancja);
                        SkompilowanaFunkcja.Metoda.Invoke(SkompilowanaFunkcja.Instancja, BindingFlags.InvokeMethod, Type.DefaultBinder, new object[] { a.zmienne, iteracje, daneWejściowe, daneWyjściowe, false }, null);
                    }
                }

            }
        }
    }
}