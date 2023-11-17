using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Diagnostics;
using static System.Math;
using System.Runtime.InteropServices.Marshalling;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.CodeAnalysis;
using System.Reflection;
using System.Runtime.Loader;

namespace TestParsera
{
    public static partial class ParserWyrażeń
    {//główne funkcje
        public static (List<string>, List<string>) TokenizujTekst(string tekst)
        {//Rozbija tekst na tokeny

            ListPrint tokeny = new(), typy = new();
            string buforTokenu = "";
            Typ typBuforu = Typ.none;
            string czystyTekst = Sanitanizuj(tekst) + '@';

            foreach (char znak in czystyTekst)
            {
                if (znak == '@')//@ oznacza koniec równania
                {
                    if (buforTokenu != "") tokeny.Add(buforTokenu);
                    break;
                }
                else if (char.IsDigit(znak) || znak == '.')//szuka ciągu liczbowego
                {//dopuszczalna jest tylko jedna kropka, przecinki nie są uznawane!
                    if ((typBuforu == Typ.słowo && buforTokenu != "") || (znak == '.' && buforTokenu.Contains('.')))
                    {//jeżeli bufor zawiera słowo , lub jest liczbą, która już posiada znak kropki
                     //wpisanie dwóch kropek z rzędu spowoduje powstanie dwóch tokenów liczbowych obok siebie
                     //jeden z nich może być zerem, a ponieważ dwa tokeny liczbowe bez znaku między nimi
                     //wywołują operację mnożenia, całość może zostać zrównana do 0
                        tokeny.Add(buforTokenu);
                        buforTokenu = "";
                    }
                    buforTokenu += znak;
                    typBuforu = Typ.liczba;
                }
                else if (char.IsAsciiLetter(znak))//szuka ciągu słownego
                {
                    if (typBuforu == Typ.liczba && buforTokenu != "")
                    {
                        tokeny.Add(buforTokenu);
                        buforTokenu = "";
                    }
                    buforTokenu += znak;
                    typBuforu = Typ.słowo;
                }
                else
                {
                    if (buforTokenu != "" && znak != '@') tokeny.Add(buforTokenu);
                    tokeny.Add(znak.ToString());
                    buforTokenu = "";
                    typBuforu = Typ.none;
                }
            }


            foreach (string token in tokeny)
            {
                if (token == ".") typy.Add(token);//pojedyńcza kropka może oznaczać łącznik pomiędzy liczbą a metodą
                else if (CzyZawieraTylkoCyfry(token) || (token.Length == 1 && char.IsLetter(token[0]))) typy.Add("S");
                else if (token.Any(char.IsAsciiLetter)) typy.Add("F");
                else typy.Add(token);
            }
            return (tokeny, typy);
        }
        public static Node BudujDrzewo(List<string> tokeny, List<string> typy)
        {/*Tworzy drzewo składni z tokenów:
        1)Z list tokenów oraz typów tworzona jest lista węzłów.
        2)Lista jest przeszukiwana pod kątem pasujących wzorócw.
          Wzorce szukane są po kolei według licznika.
        3)Po znalezioniu wzorca pasujące węzły zostają zastąpione  
          przez jeden węzeł, zawierajcy zastąpione wezły.
          Znalezioenie wzorca powoduje reset licznika.
        4)Operacja jest powtarzana aż w liście zostanie tylko 
          jeden węzeł, lub sprawdzone zostaną wszystkie wzorce
        bez trafienia (osiągnięcie maksymalnej wartości licznika)*/
            List<Node> Tree = tokeny.Zip(typy, (typ, token) => new Node(token == "S" ? "NUM" : typ, token == "S" ? typ : null)).ToList();
            int numerOperacji = 0;
            while (numerOperacji < ListaWzorców.Count)
            {
                var wzorce = ListaWzorców["wzorzec" + numerOperacji];
                int tempPos = typy.Count;
                Wzorzec? tempWzorzec = null;
                foreach (var wzorzec in wzorce)
                {
                    List<int> temp = ZnajdźWzorce(typy, wzorzec.wyrażenie);
                    //if (temp.Count > 0) Debug.Write('\n');
                    if (temp.Count > 0 && temp[0] < tempPos)
                        (tempPos, tempWzorzec) = (temp[numerOperacji != 3 ? 0 : ^1], wzorzec);
                }
                if (tempWzorzec is not null)
                {
                    List<Node> tempList = new();
                    foreach (int pos in tempWzorzec.maska) tempList.Add(Tree[tempPos + pos]);
                    Node tempNode = new(tempWzorzec.typ, tempList);
                    foreach (var element in tempWzorzec.wyrażenie)
                    {
                        Tree.RemoveAt(tempPos);
                        typy.RemoveAt(tempPos);
                    }
                    Tree.Insert(tempPos, tempNode);
                    typy.Insert(tempPos, "S");
                    numerOperacji = 0;
                }
                else numerOperacji++;
            }
            return Tree[0];
        }
        public static (string, string, StanRacjonalny) TwórzJądro(Node Drzewo, ComplexNumber[] Zmienne, bool Root = true, StanRacjonalny? stan = null)
        {//rekurencyjnie buduje kod do wykonania
            string przesunięcie = "   ";
            string tekst = "warość począkowa\n";
            if (Root) stan = new StanRacjonalny();
            if (stan != null)
            {
                string operacja = Drzewo.operacja;
                try
                {
                    int LiczbaArgumentów = 0;
                    if (Drzewo.dzieci != null) LiczbaArgumentów = Drzewo.dzieci.Count;
                    string z1, z2;
                    string PrawaStrona = "output", LewaStrona = "";
                    switch (LiczbaArgumentów)
                    {
                        case 0://Operacja typu num posiada wartosć ale nie dzieci
                            if (Drzewo.liczba != null)
                            {
                                if (stan.Zawiera(Drzewo.liczba)) tekst = stan.ZnajdźNazwę(Drzewo.liczba);
                                else
                                {
                                    string nazwaZmiennej = $"l{stan.indexLiczb++}";
                                    string typZmiennej = stan.TypZmiennej(Drzewo.liczba);
                                    tekst = nazwaZmiennej;
                                    if (typZmiennej == "Imaginary")//liczbę zespoloną można utworzyć z części urojonej "i" , która nie posiada żadnej wartości
                                        stan.tekst += $"{przesunięcie}ComplexNumber {nazwaZmiennej} = new(\"{Drzewo.liczba}\");\n";
                                    else stan.tekst += $"{przesunięcie}{typZmiennej} {nazwaZmiennej} = {Drzewo.liczba};\n";
                                    stan.liczby.Add(new(Drzewo.liczba, nazwaZmiennej, typZmiennej));
                                }
                                if (Root) stan.tekst += $"output = {tekst};\n";
                            }
                            break;
                        case 1://operacje jednoargumentowe np abs lub num
                            if (Drzewo.dzieci is not null)
                            {
                                (z1, _, stan) = TwórzJądro(Drzewo.dzieci[0], Zmienne, false, stan);
                                switch (operacja)
                                {
                                    case "NEG":
                                        PrawaStrona = $"-{z1};\n";
                                        break;
                                    case "ABS":
                                        PrawaStrona = $"Math.Abs({z1});\n";
                                        break;
                                    default:
                                        break;
                                }
                                if (!Root) LewaStrona = $"p{stan.indexWyników++}";
                                else LewaStrona = "output";
                                stan.tekst += $"{LewaStrona} = {PrawaStrona}";
                                tekst = LewaStrona;
                            }

                            break;
                        case 2://operacje dwu argumentowe, większość operacji wpada tutaj
                            if (Drzewo.dzieci is not null)
                            {
                                (z1, _, stan) = TwórzJądro(Drzewo.dzieci[0], Zmienne, false, stan);
                                (z2, _, stan) = TwórzJądro(Drzewo.dzieci[1], Zmienne, false, stan);
                                string typWyniku = (stan.CzyZespolona(z1) || stan.CzyZespolona(z2)) ? "ComplexNumber" : "double";
                                //jeżeli składnikiem operacji jest l.zesp. to wynikiem też będzie l.zesp.
                                switch (operacja)
                                {
                                    case "POW":
                                        if (stan.CzyZespolona(z1)) PrawaStrona = $"{z1}.Power({z2});\n";
                                        else PrawaStrona = $"Math.Pow({z1},{z2});\n";
                                        break;
                                    default:
                                        PrawaStrona = $"{z1} {stan.Operatory[operacja]} {z2};\n";
                                        break;
                                }
                                if (!Root)
                                {
                                    LewaStrona = $"p{stan.indexWyników}";
                                    stan.liczby.Add(new(PrawaStrona, LewaStrona, typWyniku));
                                    stan.indexWyników++;
                                }
                                else LewaStrona = "output";
                                stan.tekst += $"{przesunięcie}{typWyniku} {LewaStrona} = {PrawaStrona}";
                                tekst = LewaStrona;
                            }
                            break;
                        default://operacje wieloargumentowe zazwyczaj funkcje
                            stan.tekst += "Brak implementacji funkcji !";

                            break;
                    }
                }
                catch (Exception e)
                {
                    return ($"Błąd! Niepoprawne równanie ! : {e.Message}", "", new StanRacjonalny());
                }
                return (Root ? stan.tekst += $"{przesunięcie}Console.WriteLine(output);\n{przesunięcie}return output;" : tekst, stan.CiągZmiennych(Root), stan);
            }

            return ("Błąd! Niepoprawne równanie !", "", new StanRacjonalny());
        }
        public static string BudujOtoczkę(string jądro, Dictionary<string,string> nazwyZmiennych)
        {//dodaje potrzebne metody i zwraca informacje o przebnych zmiennych
            string przesunięcie = "    ";
            string typZwracany = jądro.Contains("ComplexNumber") ? "ComplexNumber" : "double";
            string sameZmienne = string.Join(",", nazwyZmiennych.Keys);
            string TypyPlusNazwy = string.Join(", ",nazwyZmiennych.Select(x => $"{x.Value} {x.Key}"));
            string NazwyZeSłownika = string.Join(", ", nazwyZmiennych.Select(x => $"słownikZmiennych[\"{x.Key}\"]"));
            List<string> zmienneDoPojIter = new();
            string deklarowaneZmienne = $"ComplexNumber {sameZmienne};\n";
            foreach (string nazwa in nazwyZmiennych.Keys) {
                if (nazwa != "Z") deklarowaneZmienne += $"{przesunięcie}{nazwa} = słownikZmiennych[\"{nazwa}\"];\n";
                zmienneDoPojIter.Add($"słownikZmiennych[\"{nazwa}\"]");
            }
            //string wynik = $"using System;\nnamespace TestParsera {{\n public partial class NazwaKlasy {{\n  private static {typZwracany} Kernel({nazwyZmiennych}) {{\n{kod}\n  }}\n";
            //wynik += $"  public static {typZwracany} NazwaMetody(ComplexNumber[] zmienne) {{\n   return Kernel({nazwyZmiennych});\n  }}\n }}\n}}";
            string kod = $@"using System;
using System.Collections.Generic;
namespace TestParsera {{
 public partial class NazwaKlasy {{
  public static {typZwracany} Iteracja({TypyPlusNazwy}) {{
{jądro}
  }}
  public static ComplexNumber? Pętla(Dictionary<string,ComplexNumber> słownikZmiennych,int? ilośćIteracji, ref Point[,]? macierzPunktów,ref double[,]? czasyUcieczki , bool trybJulii) {{
   if(macierzPunktów is not null)
   {{
    {deklarowaneZmienne}
    for (int i = 0; i < macierzPunktów.GetLength(0); i++)
    {{
     for (int j = 0; j < macierzPunktów.GetLength(1); j++)
     {{
      int k = 0;
      bool ucieczka = false;
      if (trybJulii)
      {{
       Z = (ComplexNumber)macierzPunktów[i, j];
       C = słownikZmiennych[""C""];
      }}
      else {{
       Z = new(0,0);//dodać inicjalizację pustej zmiennej
       C = (ComplexNumber)macierzPunktów[i, j];
      }}
      while (k<ilośćIteracji || !ucieczka) {{ 
        Z = Iteracja({sameZmienne});
        ucieczka = Z.Moduł() > 4;
      }}
      czasyUcieczki[i, j] = k;
     }}
    }}
     return null;
   }}
   else  {{
    return Iteracja({NazwyZeSłownika});
   }}
  }}
 }}
}}
";
            return kod;
        }
        public static (MethodInfo, object) KompilujRównanie(string kod,bool diagnostyka = false)
        {//Tworzy gotowe równanie matematyczne do wykonania
            var syntaxTree = CSharpSyntaxTree.ParseText(kod, new CSharpParseOptions(LanguageVersion.CSharp10));
            string? basePath = Path.GetDirectoryName(typeof(System.Runtime.GCSettings).GetTypeInfo().Assembly.Location);
            string? selfPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if(diagnostyka) Console.WriteLine(syntaxTree);
            CompilationUnitSyntax? root = syntaxTree.GetRoot() as CompilationUnitSyntax;
            if (root is not null && basePath is not null && selfPath is not null)
            {
                var references = root.Usings;
                var referencePaths = new List<string>
                {
                    typeof(object).GetTypeInfo().Assembly.Location,
                    typeof(Console).GetTypeInfo().Assembly.Location,
                    Path.Combine(basePath, "System.Runtime.dll"),
                    Path.Combine(basePath, "System.Runtime.Extensions.dll"),
                    Path.Combine(basePath, "mscorlib.dll"),
                    Path.Combine(selfPath, "TestParsera.dll")
                };
                referencePaths.AddRange(references.Select(x => Path.Combine(basePath, $"{x.Name}.dll")));
                var executableReferences = new List<PortableExecutableReference>();
                foreach (var reference in referencePaths)
                {
                    if (File.Exists(reference))
                    {
                        executableReferences.Add(MetadataReference.CreateFromFile(reference));
                    }
                }
                var compilation = CSharpCompilation.Create("KernelObliczeniowy", new[] { syntaxTree }, executableReferences, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
                using var memoryStream = new MemoryStream();
                EmitResult compilationResult = compilation.Emit(memoryStream);
                //kompilacja dll

                if (diagnostyka) foreach (var diagnostic in compilationResult.Diagnostics) Console.WriteLine(diagnostic);
                if (compilationResult.Success)
                {
                    memoryStream.Seek(0, SeekOrigin.Begin);
                    AssemblyLoadContext assemblyContext = new("KernelObliczeniowy", true);
                    Assembly assembly = assemblyContext.LoadFromStream(memoryStream);
                    //załadowanie dll do pamięci
                    //zlokalizowanie metody do wywołania
                    Type? Klasa = assembly.GetType("TestParsera.NazwaKlasy", true, true);
                    if (Klasa is not null && Klasa.FullName is not null)
                    {
                        MethodInfo? Metoda = Klasa.GetMethod("Pętla", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                        var Instancja = assembly.CreateInstance(Klasa.FullName);
                        if (Instancja is not null && Metoda is not null)
                        {
                            return (Metoda, Instancja);
                        }
                    }
                    throw new Exception("Błąd inicjalizacji jądra obliczeniowego!");
                    //var entryPoint = compilation.GetEntryPoint(CancellationToken.None);
                    //var type = assembly.GetType($"{entryPoint.ContainingNamespace.MetadataName}.{entryPoint.ContainingType.MetadataName}");
                    //var instance = assembly.CreateInstance(type.FullName);
                    //var method = type.GetMethod(entryPoint.MetadataName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                    //method.Invoke(instance, BindingFlags.InvokeMethod, Type.DefaultBinder, new object[] {}, null);
                    //assemblyContext.Unload();
                }
                throw new Exception("Kompilacja zakończona błędem!");
            }
            throw new Exception("Nie znaleziono wymaganych bibliotek!");
        }
    }
    public static partial class ParserWyrażeń
    {//funkcje i obiekty pomocnicze
        private class Wzorzec(List<string> wyrażenie, string typ, List<int> maska)
        {//template dla listy wzorców
            public List<string> wyrażenie = wyrażenie;
            public string typ = typ;
            public List<int> maska = maska;
            public override string ToString() => $"{typ}";
        }
        public class StanRacjonalny
        {
            public int indexWyników,indexLiczb = 0;
            public string tekst = "";
            public List<Zmienna> liczby = new();
            public StanRacjonalny() { }
            public readonly Dictionary<string, string> Operatory = new()
            { {"ADD","+"},{"SUB","-"},{"MUL","*"},{"DIV","/"} };
            public class Zmienna(string nazwa, string zawartość, string typZmiennej)
            {
                public readonly string nazwa = nazwa;
                public readonly string zawartość = zawartość;
                public readonly string typZmiennej = typZmiennej;
            }
            public bool Zawiera(string nazwa) => liczby.Any(x => x.nazwa == nazwa);
            public string ZnajdźNazwę(string nazwa)
            {
                Zmienna? liczba = liczby.Find(x => x.nazwa == nazwa);
                return liczba is null ? "" : liczba.zawartość;
            }
            public string ZnajdźTypZawartości(string zawartość)
            {
                Zmienna? liczba = liczby.Find(x => x.zawartość == zawartość);
                return liczba is null ? "double" : liczba.typZmiennej;
            }
            public bool CzyZespolona(string nazwaLiczby)
            {
                //sprawdza czy szukana liczba znajduje się na liście zdefinowanych zmiennych i czy jest zespolona
                //wyjątkiem jest nazwa i , która zawsze zwraca true
                if (nazwaLiczby == "i") return true;
                Zmienna? liczba = liczby.Find(x => x.nazwa == nazwaLiczby);
                liczba ??= liczby.Find(x => x.zawartość == nazwaLiczby);
                if (liczba is not null) return (liczba.typZmiennej == "ComplexNumber" || liczba.typZmiennej == "Imaginary");
                else return !CzyZawieraTylkoCyfry(nazwaLiczby);
            }
            public string TypZmiennej(string nazwaLiczby)
            {
                if (nazwaLiczby == "i") return "Imaginary";
                return CzyZespolona(nazwaLiczby) ? "ComplexNumber" : "double";
            }

            public string CiągZmiennych(bool filtruj = false)
            {
                if (filtruj)
                {
                    List<string> wynik = new();
                    foreach (Zmienna liczba in liczby)
                    {
                        if (liczba.typZmiennej == "ComplexNumber" && !liczba.nazwa.Trim().EndsWith(';')) wynik.Add($"{liczba.typZmiennej} {liczba.nazwa}");
                    }

                    return string.Join(",", wynik);
                }
                else
                {
                    string wynik = "";
                    foreach (Zmienna liczba in liczby)
                    {
                        if (liczba.typZmiennej == "ComplexNumber") wynik += ($"{liczba.typZmiennej} {liczba.nazwa}");
                    }
                    return wynik;
                }
            }
            public Dictionary<string,string> ListaZmiennych(bool filtruj = false)
            {
                Dictionary<string, string> wynik = new();
                if (filtruj)
                {
                    foreach (Zmienna liczba in liczby)
                    {
                        if (liczba.typZmiennej == "ComplexNumber" && !liczba.nazwa.Trim().EndsWith(';')) wynik.Add(liczba.nazwa,liczba.typZmiennej);
                    }

                    return wynik;
                }
                else
                {
                    foreach (Zmienna liczba in liczby)
                    {
                        if (liczba.typZmiennej == "ComplexNumber") wynik.Add(liczba.nazwa, liczba.typZmiennej);
                    }
                    return wynik;
                }
            }
        }
        //w słowniku zawarte są wzorce według których odbywa się interpretacja tokenów
        private readonly static Dictionary<string, List<Wzorzec>> ListaWzorców = new(){
            { "wzorzec0",new(){new(new(){"|","S","|"},"ABS",new(){1}) }},//wykrywa wartość absolutną
            { "wzorzec1",new(){//wykrywa wyrażenie/a zawarte w funkcji oraz metody
                new(new(){"F","(","S",")"},"FUN",new(){0,2}),//funkcja z jedną zmienną
                new(new(){"F","(","S",",","S",")"},"FUN",new(){0,2,3}),//funkcja z dwiema zmiennymi
                new(new(){"F","(","S",",","S",",","S",")"},"FUN",new(){0,2,3,4}),//funkcja z trzema zmiennymi
                new(new(){"S",".","F","(",")"},"FUN",new(){0,2}),//metoda
            }},
            { "wzorzec2",new(){new(new(){"S","^","S"},"POW",new(){0,2}) }},//wykrywa potęgowanie
            { "wzorzec3",new(){new(new(){"(","S",")"},"NUM",new(){1}) }},//wykrywa nawiasy
            { "wzorzec4",new(){//wykrywa mnożenie / dzielenie
                new(new(){"S","S"},"MUL",new(){0,1}),
                new(new(){"S","*","S"},"MUL",new(){0,2}),
                new(new(){"S","/","S"},"DIV",new(){0,2})
            }},
            { "wzorzec5",new(){//wykrywa dodawanie/odejmowanie/negację
                new(new(){"+","S"},"NUM",new(){1}),
                new(new(){"-","S"},"NEG",new(){1}),
                new(new(){"S","+","S"},"ADD",new(){0,2}),
                new(new(){"S","-","S"},"SUB",new(){0,2})
            }}
        };
        private static List<int> ZnajdźWzorce(List<string> lista, List<string> wzorzec)
        {//przeszukuje listę tokenów, aby znaleźć pasujące wzorce z listy
            List<int> trafienia = new();
            for (int i = 0; i <= lista.Count - wzorzec.Count; i++)
            {
                bool match = true;
                for (int j = 0; j < wzorzec.Count; j++)
                {
                    if (lista[i + j] != wzorzec[j])
                    {
                        match = false;
                        break;
                    }
                }
                if (match) trafienia.Add(i);
            }
            return trafienia;
        }
        private static string Sanitanizuj(string str)//zostaw tylko znaki ważne dla równania
        {
            try
            {
                return Regex.Replace(str, @"[^0-9a-zA-Z.,*^+\-/\|%@()]", "", RegexOptions.None, TimeSpan.FromSeconds(1.5));
            }
            catch (RegexMatchTimeoutException)
            {
                return "";
            }
        }
        private enum Typ { liczba, słowo, none }//możliwe typy tokenu
        private static bool CzyZawieraTylkoCyfry(string str) => str.All(x => char.IsAsciiDigit(x) || x == '.');
        private static (dynamic, bool) CzyDouble(dynamic com) => (com, com.GetType() == typeof(double));
        internal class ListPrint : List<string>
        {
            public override string ToString() => $" {string.Join(" , ", this)} ";
        }
        public class Node//obiekt bazowy dla drzewa wyrażeń
        {
            internal List<Node>? dzieci;
            internal string? liczba;
            internal string operacja;
            internal Node(string operacja, string? liczba = null, List<Node>? dzieci = null)
            {
                this.dzieci = dzieci;
                this.liczba = liczba;
                this.operacja = operacja;
            }
            internal Node(string oepracja, List<Node> dzieci, string? liczba = null)
            {
                this.dzieci = dzieci;
                this.liczba = liczba;
                this.operacja = oepracja;
            }
            public override string ToString() => $"{operacja} {(liczba is not null ? liczba : dzieci is not null ? "(" + string.Join(",", dzieci) + " )" : "")} ";
        }
    }
}