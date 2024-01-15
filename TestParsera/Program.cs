using System.Reflection;
using System.Runtime.Versioning;
using ReImagine.Obiekty;
namespace ParserWyrażeń
{
    //1.odczyt             v
    //2.tokenizacja        v
    //3.budowa drzewa      v
    //4.kod podstawowy     v
    //5.kod dodatkowy      v
    //6.kompilacja kodu    v
    internal class Program
    {
        //static readonly List<ComplexNumber> zmienne = new() { new(4, 4), new(0.5, 0.5), new(1, 1), new(3, 3) };
        //static readonly Point[,] daneWejściowe = new Point[3, 3] { { new(0, 0), new(1, 1), new(2, 2) }, { new(0, 1), new(1, 2), new(2, 0) }, { new(1, 0), new(2, 1), new(0, 2) } };
        //static readonly double[,] daneWyjściowe = new double[3, 3];
        //static readonly int iteracje = 1;

        [SupportedOSPlatform("windows")]
        static void Main()
        {
            /*Console.BufferHeight = 2000;
            Console.BufferWidth = 152;
            //Parser a = new() { tekst = "min(|C.re()|,im(C).abs())+min(|C.re()+Z|,im(C).abs())" };
            ParserWyrażeń.Parser a = new();
            a.UstawRównanie("Z+Z*C*C+D+D*D");
            a.TokenizujTekst();
            a.BudujDrzewo();
            a.TwórzJądro();
            a.TwórzOtoczkę();
            int i = 0;
            //foreach (var para in a.zmienne) a.zmienne[para.Key] = zmienne[i++];
            //var funkcja = a.KompilujRównanie();
            //funkcja.Item1.Invoke(funkcja.Item2, BindingFlags.InvokeMethod, Type.DefaultBinder, new object[] { a.zmienne, iteracje, daneWejściowe, daneWyjściowe, false }, null);
            Console.ReadKey();*/
        }
    }
}