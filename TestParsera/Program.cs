using System.Reflection;
using System.Diagnostics;
using System.Runtime.Versioning;

namespace TestParsera
{
    //1.odczyt             v
    //2.tokenizacja        v
    //3.budowa drzewa      v
    //4.kod podstawowy     v
    //5.kod dodatkowy      x
    //6.kompilacja kodu    v
    internal class Program
    {
        static readonly Dictionary<string,ComplexNumber> zmienne = new(){ { "Z", new(0.5, 0.5) }, { "C",new(1, 1) },{ "E",new(3, 3) } };

        [SupportedOSPlatform("windows")]
        static void Main()
        {
            Console.BufferHeight = 2000;
            Console.BufferWidth = 152;
            //Parser a = new() { tekst = "min(|C.re()|,im(C).abs())+min(|C.re()+Z|,im(C).abs())" };
            Parser a = new() { tekst = "Z*Z+C" };
            a.TokenizujTekst();
            a.BudujDrzewo();
            a.TwórzJądro();
            a.TwórzOtoczkę();
            var funkcja = a.KompilujRównanie(true);
            funkcja.Item1.Invoke(funkcja.Item2, BindingFlags.InvokeMethod, Type.DefaultBinder, new object[] { zmienne,1,null,null,false }, null);
        }
    }   
}