using System.Reflection;
using System.Diagnostics;

namespace TestParsera
{
    //1.odczyt              v
    //2.tokenizacja         v
    //3.budowa drzewa       v
    //4.stworzenie kodu     v
    //5.dokumentacja kodu   x
    //6.kompilacja kodu     v
    internal class Program
    {
        static readonly ComplexNumber[] zmienne = { new(2, 2), new(1, 1),new(3,3) };
        static void Main()
        {
            Console.BufferHeight = 2000;
            Console.BufferWidth = 152;
            //string[] testy = { "Z.re()", "...", "Z*Z+C*C+Z", "3..3", "Z", "Z+C", "2Z+C", "2^10", "re(Z)+C*C*C*C*C*C*C*C*C*C", "2x^3+3y^2-8z+q","2+2i+z" };
            string[] testy = { "Z*Z+C+E" };
            //Console.WriteLine(TestRównania1(testy[0], powtórzenia));
            //Console.WriteLine(TestRównania1(testy[0], powtórzenia));
            //Console.WriteLine(TestRównania2(testy[0], powtórzenia));
            //Console.WriteLine(TestRównania2(testy[0], powtórzenia));
            Console.WriteLine(testy[0] + "  =>");
            Tuple<List<string>, List<string>> temp = ParserWyrażeń.TokenizujTekst(testy[0]).ToTuple();
            ParserWyrażeń.Node drzewo = ParserWyrażeń.BudujDrzewo(temp.Item1, temp.Item2);
            (string kod, string _, var stan) = ParserWyrażeń.TwórzJądro(drzewo, zmienne);
            kod = ParserWyrażeń.BudujOtoczkę(kod, stan.ListaZmiennych(true));
            //try
            //{
                var kompilacja = ParserWyrażeń.KompilujRównanie(kod, true);
                Dictionary<string, ComplexNumber> parametry = new();
                int i = 0;
                foreach (var para in stan.ListaZmiennych(true)) {
                    parametry.Add(para.Key, zmienne[i++]);
                }
            //Point[,] macierzPunktów = new Point[3, 3] { { new(1,1),new(1,2),new(1,3)},{ new(2, 1), new(2, 2), new(3, 3) },{ new(3, 1), new(3, 2), new(3, 3) } };
            Point[,]? macierzPunktów = null;
            double[,] czasyUcieczki = new double[3, 3];
            var wynik = kompilacja.Item1.Invoke(kompilacja.Item2, BindingFlags.InvokeMethod, Type.DefaultBinder, new object[] { parametry, 1, macierzPunktów, czasyUcieczki, false }, null);
            if(wynik is not null)Console.WriteLine(wynik.ToString());
            //}
            //catch (Exception ex) { Console.WriteLine(ex.Message); }
        }
        public static string TestRównania2(string równanie, int powtórzenia) {
            Console.WriteLine("Metoda 2: Kompilacja równania");
            string wynik = "";
            var watch = Stopwatch.StartNew();//test prędkości funkcji
            Tuple<List<string>, List<string>> temp = ParserWyrażeń.TokenizujTekst(równanie).ToTuple();
            watch.Stop();
            wynik += $"Tokenizacja: {watch.ElapsedMilliseconds}ms\n";
            watch.Restart();
            ParserWyrażeń.Node drzewo = ParserWyrażeń.BudujDrzewo(temp.Item1, temp.Item2);
            watch.Stop();
            wynik += $"Budowa drzewa: {watch.ElapsedMilliseconds}ms\n";
            watch.Restart();
            (string kod, string _, var stan) = ParserWyrażeń.TwórzJądro(drzewo, zmienne);
            watch.Stop();
            wynik += $"Budowa jądra: {watch.ElapsedMilliseconds}ms\n";
            watch.Restart();
            kod = ParserWyrażeń.BudujOtoczkę(kod, stan.ListaZmiennych());
            watch.Stop();
            wynik += $"Linkowanie: {watch.ElapsedMilliseconds}ms\n";
            watch.Restart();
            var funkcja = ParserWyrażeń.KompilujRównanie(kod);
            watch.Stop();
            wynik += $"Kompilacja: {watch.ElapsedMilliseconds}ms\n";
            watch.Restart();
            for (int i = 0; i < powtórzenia; i++) funkcja.Item1.Invoke(funkcja.Item2, BindingFlags.InvokeMethod, Type.DefaultBinder, new object[] {zmienne}, null);
            watch.Stop();
            wynik += $"Obliczenia: {watch.ElapsedMilliseconds}ms\n";
            watch.Reset();
            return wynik;
        }
        public static string TestRównania1(string równanie, int powtórzenia)
        {
            Console.WriteLine("Metoda 1: Ewaluacja równania");
            string wynik = "";
            var watch = Stopwatch.StartNew();//test prędkości funkcji
            var (tokeny, typy) = MathProcessing.Tokenizer(równanie);
            watch.Stop();
            wynik += $"{tokeny}\n{typy}\nTokenizacja: {watch.ElapsedMilliseconds}ms\n";
            watch.Restart();
            var Drzewo = MathProcessing.BudowaDrzewa(tokeny, typy);
            watch.Stop();
            wynik += $"Budowa drzewa: {watch.ElapsedMilliseconds}ms\n";
            Dictionary<string, ComplexNumber> zmienne = new()
            {
                {  "Z",new(1, 1) },
                {  "C",new(2, 2) }
            };
            watch.Restart();
            ComplexNumber a = new(0);
            for (int i = 0; i < powtórzenia; i++) a = new ComplexNumber(MathProcessing.EwaluacjaDrzewa(Drzewo, true, zmienne));
            Console.WriteLine(a);
            watch.Stop();
            wynik += $"Obliczenia: {watch.ElapsedMilliseconds}ms\n";
            watch.Reset();
            return wynik;
        }
    }   
}