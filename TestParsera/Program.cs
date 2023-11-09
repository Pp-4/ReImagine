using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices.Marshalling;


using static System.Math;
using TestParsera;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.CodeAnalysis.Text;
using Microsoft.CodeAnalysis;

namespace TestParsera
{//1. Zamiana tekstu na tokeny
 //2. Stworzenie drzewa operacji
 //3. Podmiana liczb zespolonych[0..n] na pary x[0..n], y[]

    //"2z+2c"                               1.odczyt
    //"2","z","+","2","c"                   2.tokenizacja
    //ADD(MUL(2,Z),MUL(2,C))                3.budowa drzewa
    //(2*x[0],2*y[0])+(2*x[1],2*y[1])       4.przypisanie zmiennych
    //(2*x[0]+2*x[1],2*y[0]+2*y[1])         5.skrócenie równania
    //wynik = (2*(x[0]+x[1]),2*(y[0]+y[1])) 6.kompilacja kodu
    internal class Program
    {
        static void Main()
        {
            //string[] testy = { "Z.re()", "...", Z*Z+C*C+Z", "3..3", "Z", "Z+C", "2Z+C", "2^10", "re(Z)+C*C*C*C*C*C*C*C*C*C" };
            string[] testy = { "1" };
            ComplexNumber[] zmienne = { new(0, 0), new(1, 1) };
            //foreach (string równanie in testy) Console.WriteLine(TestRównania(równanie));
            foreach (string równanie in testy)
            {
                Console.WriteLine(równanie + "  =>");
                Tuple<List<string>, List<string>> temp = ParserWyrażeń.TokenizujTekst(równanie).ToTuple();
                //Console.WriteLine($"{temp.Item1}\n{temp.Item2}  =>");
                ParserWyrażeń.Node drzewo = ParserWyrażeń.BudujDrzewo(temp.Item1, temp.Item2);
                //Console.WriteLine(drzewo + "  =>");
                string wynik = ParserWyrażeń.RacjonalizujDrzewo(drzewo, zmienne).Item1;
                Console.WriteLine(wynik);
                KompliacjaRównania(wynik);
            }

        }
        public static string TestRównania(string równanie)
        {
            string wynik = "";
            var watch = Stopwatch.StartNew();//test prędkości funkcji
            var (tokeny, typy) = MathProcessing.Tokenizer(równanie);
            watch.Stop();
            wynik += $"{tokeny}\n{typy}\nTokenizacja: {watch.ElapsedMilliseconds}ms, ";
            watch.Restart();
            var Drzewo = MathProcessing.BudowaDrzewa(tokeny, typy);
            watch.Stop();
            wynik += $"Budowa drzewa: {watch.ElapsedMilliseconds}ms, ";
            Dictionary<string, ComplexNumber> zmienne = new()
            {
                {  "Z",new(1, 1) },
                {  "C",new(2, 2) }
            };
            watch.Restart();
            ComplexNumber a = new(0);
            for (int i = 0; i < 1000000; i++) a = new ComplexNumber(MathProcessing.EwaluacjaDrzewa(Drzewo, true, zmienne));
            watch.Stop();
            wynik += $"Obliczenia: {watch.ElapsedMilliseconds}ms";
            watch.Reset();
            return wynik;
        }
        public static void KompliacjaRównania(string kod) {

            string code = @"

using System;
namespace TestParsera{
    public class DynamicMethod
    {
        public static ComplexNumber Execute()
        {
            TestParsera.ComplexNumber output = new(0);
            double l0 = 2;
            output = new(l0);
            return output;
        }
    }
}
        ";

            SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(code);

            // Tworzymy kompilator C#.
            CSharpCompilation compilation = CSharpCompilation.Create(
                "DynamicAssembly",
                new[] { syntaxTree },
                new[] { MetadataReference.CreateFromFile(typeof(object).GetTypeInfo().Assembly.Location) },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

            // Generujemy kod w postaci asemblaży.
            using (var assemblyStream = new MemoryStream())
            using (var pdbStream = new MemoryStream())
            {
                EmitResult emitResult = compilation.Emit(assemblyStream, pdbStream);

                if (!emitResult.Success)
                {
                    Console.WriteLine("Błąd kompilacji:");
                    foreach (var diagnostic in emitResult.Diagnostics)
                    {
                        Console.WriteLine(diagnostic);
                    }
                }
                else
                {
                    // Wczytujemy skompilowany kod.
                    assemblyStream.Seek(0, SeekOrigin.Begin);
                    Assembly assembly = Assembly.Load(assemblyStream.ToArray());
                    Type dynamicMethodType = assembly.GetType("DynamicMethod");

                    // Tworzymy instancję skompilowanej klasy.
                    object dynamicMethodInstance = Activator.CreateInstance(dynamicMethodType);

                    // Wywołujemy metodę z przekazaniem macierzy jako parametru.
                    MethodInfo executeMethod = dynamicMethodType.GetMethod("Execute");
                    //executeMethod.Invoke(dynamicMethodInstance, new object[] { matrix, passes });
                    executeMethod.Invoke(dynamicMethodInstance, new object[] {});
                }
            }
        }
    }
}