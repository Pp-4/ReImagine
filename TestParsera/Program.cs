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
        static void Main()
        {
            //string[] testy = { "Z.re()", "...", "Z*Z+C*C+Z", "3..3", "Z", "Z+C", "2Z+C", "2^10", "re(Z)+C*C*C*C*C*C*C*C*C*C", "2x^3+3y^2-8z+q" };
            string[] testy = { "2x^3+3y^2-8z+q" };
            ComplexNumber[] zmienne = { new(0, 0), new(1, 1) };
            //foreach (string równanie in testy) Console.WriteLine(TestRównania(równanie));

            foreach (string równanie in testy)
            {
                Console.WriteLine(równanie + "  =>");
                Tuple<List<string>, List<string>> temp = ParserWyrażeń.TokenizujTekst(równanie).ToTuple();
                //Console.WriteLine($"{temp.Item1}\n{temp.Item2}  =>");
                ParserWyrażeń.Node drzewo = ParserWyrażeń.BudujDrzewo(temp.Item1, temp.Item2);
                //Console.WriteLine(drzewo + "  =>");
                (string wynik, string listaZmiennych, var _) = ParserWyrażeń.TwórzKod(drzewo, zmienne);
                try
                {
                    ParserWyrażeń.KompilujRównanie(wynik, listaZmiennych);
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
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
        public static void Biblioteki() {
            int indent = 0;
            // Display the set of assemblies our assemblies reference.
            Assembly a = typeof(Program).Assembly;
            Display(indent, "Referenced assemblies:");
            foreach (AssemblyName an in a.GetReferencedAssemblies())//an może mieć właściwości typu null
            {
                Display(indent + 1, "Name={0}, Version={1}, Culture={2}, PublicKey token={3}", NullResolve(an.Name), NullResolve(an.Version), an.CultureInfo.Name, (BitConverter.ToString(an.GetPublicKeyToken())));

            }
            static string NullResolve<T>(T? tekst) {
                if (tekst is null) return "";
                string? wynik = tekst.ToString();
                if(wynik is null) return "";
                else return wynik;
            }
        }
        public static void Display(int indent, string format, params object[] param)
        {
            Console.Write(new string(' ', indent * 2));
            Console.WriteLine(format, param);
        }
    }   
}