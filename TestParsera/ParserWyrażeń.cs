using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.CodeAnalysis;
using System.Reflection;
using System.Runtime.Loader;

namespace TestParsera
{
    public static class Rozszerzenia
    {
        public static string ListPrint(this List<string>? lista) => lista is not null ? $" {string.Join(" , ", lista)} " : "";
    }
    public class Parser
    {
        internal string? tekst;//                               Etap 0
        internal List<string>? tokeny, typy;//                  Etap 1
        internal Node? drzewoWyrażeń;//                         Etap 2
        internal StanRacjonalny? stan;//                        Etap 3
        internal Dictionary<string, ComplexNumber> zmienne;//   Etap 3
        internal string? kodJądra, całyKod;//                    Etap 3 , Etap 4
        public Parser() { }
        internal static class FunkcjePomocnicze
        {
            internal class Wzorzec(List<string> wyrażenie, string typ, List<int> maska)
            {//template dla listy wzorców
                public List<string> wyrażenie = wyrażenie;
                public string typ = typ;
                public List<int> maska = maska;
                public override string ToString() => $"{typ}";
            }
            //w słowniku zawarte są wzorce według których odbywa się interpretacja tokenów
            internal readonly static Dictionary<string, List<Wzorzec>> ListaWzorców = new(){
            { "wzorzec0",new(){new(new(){"|","S","|"},"ABS",new(){1}) }},//wykrywa wartość absolutną
            { "wzorzec1",new(){//wykrywa wyrażenie/a zawarte w funkcji oraz metody
                new(new(){"F","(","S",")"},"FUN",new(){0,2}),//funkcja z jedną zmienną
                new(new(){"F","(","S",",","S",")"},"FUN",new(){0,2,4}),//funkcja z dwiema zmiennymi
                new(new(){"F","(","S",",","S",",","S",")"},"FUN",new(){0,2,3,6}),//funkcja z trzema zmiennymi
                new(new(){"F","(","S",",","S",",","S", ",", "S", ")"},"FUN",new(){0,2,3,6,8}),//funkcja z czterema zmiennymi
                new(new(){"S",".","F","(",")"},"FUN",new(){2,0}),//metoda - kolejność odwrócona ponieważ pierwszym parametrum musi być nazwa funkcji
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
            internal static List<int> ZnajdźWzorce(List<string> lista, List<string> wzorzec)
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
            internal static string Sanitanizuj(string str)//zostaw tylko znaki ważne dla równania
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
            internal static bool CzyZawieraTylkoCyfry(string str) => str.All(x => char.IsAsciiDigit(x) || x == '.');
            static (dynamic, bool) CzyDouble(dynamic com) => (com, com.GetType() == typeof(double));
            /// <summary>
            /// Znajduje jekigo typu będzie wynik funkcij, przy podaniu parametrów określonego typu
            /// oraz w jakiej klasie szukać danej operacji
            /// </summary>
            /// <param name="nazwaFunkcji">nazwa funkcji ,której kontekst ma zostać znaleziony</param>
            /// <param name="typyParametrów">lista typów parametrów, na których zostanie uruchomiona funkcja</param>
            /// <returns>poprawna nazwa funkcji,typ wyniku funkcji, nazwa klasy</returns>
            /// <exception cref="Exception">pusta lista parametrów</exception>
            static internal (string, string, string) ZnajdźKontekstFunkcji(string nazwaFunkcji, List<string> typyParametrów)
            {

                // HACK da się to zrobić lepiej ,np korzystając z refleksji sprawidzić jakie metody mają klasy
                if (typyParametrów.Count < 1) throw new Exception("Wymagane podanie co najmniej jednego typu parametru!");
                string klasaOperacji, typOperacji;
                switch (nazwaFunkcji.ToLower())
                {
                    case "sprzężenie":
                    case "sprzezenie":
                    case "spr":
                    case "con":
                    case "conjugate":
                        typOperacji = "ComplexNumber";
                        klasaOperacji = "ComplexMath";
                        break;
                    case "moduł":
                    case "modul":
                    case "argument":
                    case "arg":
                        typOperacji = "double";
                        klasaOperacji = "ComplexMath";
                        break;
                    case "re":
                    case "real":
                    case "im":
                    case "img":
                    case "imaginary":
                        typOperacji = "double";
                        klasaOperacji = "";
                        break;
                    case "cos":
                    case "tan":
                    case "ctan":
                    case "sin":
                    case "asin":
                    case "acos":
                    case "atan":
                    case "actan":
                    case "pow":
                    case "sqrt":
                    case "abs":
                    case "mod":
                    case "min":
                    case "max ":
                        typOperacji = NajwyższyTypParametrów(typyParametrów);
                        klasaOperacji = typOperacji == "ComplexNumber" ? "ComplexMath" : "Math";
                        break;
                    case "equal":
                    case "eql":
                    case "less":
                    case "more":
                        klasaOperacji = NajwyższyTypParametrów(typyParametrów) == "ComplexNumber" ? "ComplexMath" : "Math";
                        typOperacji = "bool";
                        break;
                    default: throw new Exception("Nie znaleziono funkcji o takiej nazwie!");
                }
                string poprawnaNazwaFunkcj;
                poprawnaNazwaFunkcj = nazwaFunkcji switch
                {
                    "sprzężenie" => "Sprzężenie",
                    "sprzezenie" => "Sprzężenie",
                    "spr" => "Sprzężenie",
                    "con" => "Sprzężenie",
                    "conjugate" => "Sprzężenie",
                    "moduł" => "Moduł",
                    "modul" => "Moduł",
                    "argument" => "Argument",
                    "arg" => "Argument",
                    "re" => "Real",
                    "real" => "Real",
                    "im" => "Img",
                    "img" => "Img",
                    "imaginary" => "Img",
                    "cos" => "Cos",
                    "tan" => "Tan",
                    "ctan" => "Tanh",
                    "sin" => "Sin",
                    "asin" => "Asin",
                    "acos" => "Acos",
                    "atan" => "Atan",
                    "actan" => "Atanh",
                    "pow" => typOperacji == "double" ? "Pow" : "Power",
                    "sqrt" => "Sqrt",
                    "abs" => typOperacji == "double" ? "Abs" : "Absolute",
                    "mod" => "Mod",
                    "min" => "Min",
                    "max " => "Max",
                    "equal" => "Equals",
                    "eql" => "Equals",
                    "less" => "Less",// TODO takie operacje są nieprawidłowe w tym kontekście
                    "more" => "More",
                    _ => ""
                };
                return (poprawnaNazwaFunkcj, typOperacji, klasaOperacji);
            }
            /// <summary>
            /// zwraca najwyży hierarchią typ parametru
            /// </summary>
            /// <param name="TypyParametrów">lista parametrów</param>
            /// <returns>typ parametru</returns>
            static string NajwyższyTypParametrów(List<string> TypyParametrów)
            {
                List<int> hierarhia = new();
                foreach (string typ in TypyParametrów) hierarhia.Add((typ == "ComplexNumber" || typ == "Imaginary") ? 2 : (typ == "double" || typ == "integer") ? 1 : 0);
                return hierarhia.Max() == 2 ? "ComplexNumber" : "double";
            }
        }
        /// <summary>
        /// Rozbija tekst na tokeny
        /// używa kropki jako separatora części po przecinku
        /// </summary>
        /// <param name="tekst">tekst do rozbicia na tokeny</param>
        /// <returns>lista string tokenów oraz lista string typów</returns>
        public (List<string>, List<string>) TokenizujTekst(string? tekst = null)
        {//Rozbija tekst na tokeny
            tekst ??= this.tekst is null ? "" : this.tekst;
            tokeny = new();
            typy = new();
            string buforTokenu = "", typBuforu = "none", czystyTekst = FunkcjePomocnicze.Sanitanizuj(tekst) + '@';

            foreach (char znak in czystyTekst)
            {
                if (znak == '@')//@ oznacza koniec równania
                {
                    if (buforTokenu != "") tokeny.Add(buforTokenu);
                    break;
                }
                else if (char.IsDigit(znak) || znak == '.')//szuka ciągu liczbowego
                {//dopuszczalna jest tylko jedna kropka, przecinki nie są uznawane!
                    if ((typBuforu == "słowo" && buforTokenu != "") || (znak == '.' && buforTokenu.Contains('.')))
                    {//jeżeli bufor zawiera słowo , lub jest liczbą, która już posiada znak kropki
                     //wpisanie dwóch kropek z rzędu spowoduje powstanie dwóch tokenów liczbowych obok siebie
                     //jeden z nich może być zerem, a ponieważ dwa tokeny liczbowe bez znaku między nimi
                     //wywołują operację mnożenia, całość może zostać zrównana do 0
                        tokeny.Add(buforTokenu);
                        buforTokenu = "";
                    }
                    buforTokenu += znak;
                    typBuforu = "liczba";
                }
                else if (char.IsAsciiLetter(znak))//szuka ciągu słownego
                {
                    if (typBuforu == "liczba" && buforTokenu != "")
                    {
                        tokeny.Add(buforTokenu);
                        buforTokenu = "";
                    }
                    buforTokenu += znak;
                    typBuforu = "słowo";
                }
                else
                {
                    if (buforTokenu != "" && znak != '@') tokeny.Add(buforTokenu);
                    tokeny.Add(znak.ToString());
                    buforTokenu = "";
                    typBuforu = "none";
                }
            }

            foreach (string token in tokeny)
            {
                if (token == ".") typy.Add(token);//pojedyńcza kropka może oznaczać łącznik pomiędzy liczbą a metodą
                else if (FunkcjePomocnicze.CzyZawieraTylkoCyfry(token) || (token.Length == 1 && char.IsLetter(token[0]))) typy.Add("S");
                else if (token.Any(char.IsAsciiLetter)) typy.Add("F");
                else typy.Add(token);
            }

            return (tokeny, typy);
        }
        /// <summary>
        /// Tworzy drzewo składni z tokenów:
        ///  1. Z list tokenów oraz typów tworzona jest lista węzłów.
        ///  2. Lista jest przeszukiwana pod kątem pasujących wzorócw.
        ///   Wzorce szukane są po kolei według licznika.
        ///  3. Po znalezioniu wzorca pasujące węzły zostają zastąpione
        ///   przez jeden węzeł, zawierajcy zastąpione wezły.
        ///   Znalezioenie wzorca powoduje reset licznika.
        ///  4. Operacja jest powtarzana aż w liście zostanie tylko
        ///   jeden węzeł, lub sprawdzone zostaną wszystkie wzorce
        ///   bez trafienia(osiągnięcie maksymalnej wartości licznika)
        /// </summary>
        /// <param name="tokeny">lista string zawierająca tokeny</param>
        /// <param name="typy"> lista string zawierająca typy</param>
        /// <returns>drzewo binarne zawierające hierarchię równania</returns>
        public Node BudujDrzewo(List<string>? tokeny = null, List<string>? typy = null)
        {
            tokeny ??= this.tokeny is null ? new() : this.tokeny;
            typy ??= this.typy is null ? new() : this.typy;
            List<Node> Tree = tokeny.Zip(typy, (typ, token) => new Node(token == "S" ? "NUM" : typ, token == "S" ? typ : null)).ToList();
            int numerOperacji = 0;
            while (numerOperacji < FunkcjePomocnicze.ListaWzorców.Count)
            {
                var wzorce = FunkcjePomocnicze.ListaWzorców["wzorzec" + numerOperacji];
                int tempPos = typy.Count;
                FunkcjePomocnicze.Wzorzec? tempWzorzec = null;
                foreach (var wzorzec in wzorce)
                {
                    List<int> temp = FunkcjePomocnicze.ZnajdźWzorce(typy, wzorzec.wyrażenie);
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
            drzewoWyrażeń = Tree[0];
            return Tree[0];
        }
        /// <summary>
        /// rekurencyjnie buduje jądro kodu do kompilacji
        /// </summary>
        /// <param name="Drzewo">Drzewo wyrażeń do przeszukania</param>
        /// <param name="Root">oznacza początek drzewa , nie ruszać</param>
        /// <returns>tekst zawierający jądro kodu oraz listę potrzebnyych zmiennych, lista nie zawiera żadnych oblicznonych wartości</returns>
        public (string, Dictionary<string, ComplexNumber>) TwórzJądro(Node? drzewoWyrażeń = null, bool Root = true)
        {// TODO niektóre operacje nie zwracaja prawidłowych typów, cała funkcja jest do poprawy
            drzewoWyrażeń ??= this.drzewoWyrażeń;
            if (drzewoWyrażeń is null) return ("Błąd! Brak drzewa wyrażeń !", this.zmienne);
            typy ??= this.typy is null ? new() : this.typy;
            string przesunięcie = "   ";
            string? temp = "warość począkowa\n";
            int stanPól = (drzewoWyrażeń.dzieci is not null ? 2 : 0) + (drzewoWyrażeń.liczba is not null ? 1 : 0) + (drzewoWyrażeń.operacja is not null ? 4 : 0);
            if (Root)
            {
                stan = new StanRacjonalny();
                zmienne = new();
            }
            if (stan != null && stanPól > 3 && stanPól < 7)
            {
                string operacja = drzewoWyrażeń.operacja is not null ? drzewoWyrażeń.operacja : "brak operacji";
                int LiczbaDzieci = drzewoWyrażeń.dzieci is not null ? drzewoWyrażeń.dzieci.Count : 0;
                List<string> z1zn = new();
                for (int i = 0; i < LiczbaDzieci; i++) z1zn.Add("");
                string PrawaStrona = "output", LewaStrona = "", typWyniku = "";
                if (LiczbaDzieci == 0)
                {//tworzenie liczb lub zwracanie nazw funkcji
                    if (stanPól == 4) temp = operacja;//zwracanie nazwy funkcji
                    else if (stanPól == 5)
                    {
                        temp = stan.ZnajdźNazwę(drzewoWyrażeń.liczba);//sprawdź czy podana liczba jest już na liście
                        if (temp is null)
                        {
                            string nazwaZmiennej = $"l{stan.indexLiczb++}";
                            string typZmiennej = stan.TypZmiennej(drzewoWyrażeń.liczba);
                            zmienne.Add(drzewoWyrażeń.liczba, new(0, 0));
                            temp = nazwaZmiennej;
                            if (typZmiennej == "Imaginary") //liczbę zespoloną można utworzyć z części urojonej "i" , która nie posiada żadnej wartości
                                kodJądra += $"{przesunięcie}ComplexNumber {nazwaZmiennej} = new(\"{drzewoWyrażeń.liczba}\");\n";
                            else kodJądra += $"{przesunięcie}{typZmiennej} {nazwaZmiennej} = {drzewoWyrażeń.liczba};\n";
                            stan.liczby.Add(new(drzewoWyrażeń.liczba, nazwaZmiennej, typZmiennej));
                        }
                    }
                    if (Root) kodJądra += $"output = {temp};\n";
                }
                else
                {//funkcje operujące na parametrach
                    for (int i = 0; i < z1zn.Count; i++) (z1zn[i], _) = TwórzJądro(drzewoWyrażeń.dzieci[i], false);
                    switch (operacja)
                    {
                        case "NEG":
                            PrawaStrona = $"-{z1zn[0]};\n";
                            break;
                        case "POW":
                            if (stan.CzyZespolona(z1zn[0])) PrawaStrona = $"{z1zn[0]}.Power({z1zn[1]});\n";
                            else PrawaStrona = $"Math.Pow({z1zn[0]},{z1zn[1]});\n";
                            typWyniku = z1zn.Any(stan.CzyZespolona) ? "ComplexNumber" : "double";
                            break;
                        case "ABS":
                            if (stan.CzyZespolona(z1zn[0])) PrawaStrona = $"{z1zn[0]}.Absolute();\n";
                            else PrawaStrona = $"Math.Abs({z1zn[0]});\n";
                            typWyniku = z1zn.Any(stan.CzyZespolona) ? "ComplexNumber" : "double";
                            break;
                        case "FUN":
                            (string nazwaFunkcji, typWyniku, string klasa) = FunkcjePomocnicze.ZnajdźKontekstFunkcji(z1zn[0], z1zn.Skip(1).ToList());
                            bool pustaKlasa = klasa == "";
                            PrawaStrona = $"{klasa}{(pustaKlasa ? z1zn[1] : "")}.{nazwaFunkcji}({string.Join(",", z1zn.Skip(pustaKlasa ? 2 : 1))});\n";
                            break;
                        default:
                            typWyniku = z1zn.Any(stan.CzyZespolona) ? "ComplexNumber" : "double";
                            PrawaStrona = $"{z1zn[0]} {stan.Operatory[operacja]} {z1zn[1]};\n";
                            break;
                    }
                    if (!Root)
                    {
                        LewaStrona = $"p{stan.indexWyników}";
                        stan.liczby.Add(new(PrawaStrona, LewaStrona, typWyniku));
                        stan.indexWyników++;
                    }
                    else LewaStrona = "output";
                    kodJądra += $"{przesunięcie}{typWyniku} {LewaStrona} = {PrawaStrona}";
                    temp = LewaStrona;
                }
                if (Root)
                {
                    kodJądra += $"{przesunięcie}Console.WriteLine(output);\n{przesunięcie}return output;";
                    return (kodJądra, zmienne);
                }
                else return (temp, zmienne);
            }
            else
            {
                string błąd = stanPól switch
                {
                    0 => "pusty węzeł",
                    1 => "brak operacji do wykonania na liczbie",
                    2 => "brak operacji",
                    3 => "brak operacji, podano liczbę oraz parametry",
                    7 => "pełen węzeł, za dużo danych",
                    _ => "nieznany błąd",
                };
                return ($"Błąd! {błąd} !", zmienne);
            }
        }
        public string TwórzOtoczkę(string? kodJądra = null, Dictionary<string, ComplexNumber>? zmienne = null)
        {//dodaje potrzebne metody i zwraca informacje o przebnych zmiennych
            kodJądra ??= this.kodJądra;
            if (kodJądra is null) return ("Błąd! Brak kodu !");
            zmienne ??= this.zmienne;
            if (zmienne is null) return ("Błąd! Brak zmiennych !");
            string przesunięcie = "    ";
            string typZwracany = kodJądra.Contains("ComplexNumber output") ? "ComplexNumber" : "double";
            string sameZmienne = string.Join(",", zmienne.Keys);
            string TypyPlusNazwy = string.Join(", ", zmienne.Select(x => $"{x.Value.GetType().Name} {x.Key}"));
            string NazwyZeSłownika = string.Join(", ", zmienne.Select(x => $"słownikZmiennych[\"{x.Key}\"]"));
            List<string> zmienneDoPojIter = new();
            string deklarowaneZmienne = $"ComplexNumber {sameZmienne};\n";
            foreach (string nazwa in zmienne.Keys)
            {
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
{kodJądra}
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
            this.całyKod = kod;
            return kod;
        }
        public (MethodInfo, object) KompilujRównanie(bool diagnostyka = false, string? całyKod = null)
        {//Tworzy gotowe równanie matematyczne do wykonania
            całyKod ??= this.całyKod;
            if (kodJądra is null) throw new Exception("Błąd! Brak kodu !");
            var syntaxTree = CSharpSyntaxTree.ParseText(całyKod, new CSharpParseOptions(LanguageVersion.CSharp10));
            string? basePath = Path.GetDirectoryName(typeof(System.Runtime.GCSettings).GetTypeInfo().Assembly.Location);
            string? selfPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (diagnostyka) Console.WriteLine(syntaxTree);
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
        /// <summary>
        /// obiekt bazowy dla drzewa wyrażeń
        /// </summary>
        public class Node
        {
            internal List<Node>? dzieci;
            internal string? liczba;
            internal string operacja;
            public Node(string operacja, string? liczba = null, List<Node>? dzieci = null)
            {
                this.dzieci = dzieci;
                this.liczba = liczba;
                this.operacja = operacja;
            }
            public Node(string oepracja, List<Node> dzieci, string? liczba = null)
            {
                this.dzieci = dzieci;
                this.liczba = liczba;
                this.operacja = oepracja;
            }
            public override string ToString() => $"{operacja} {(liczba is not null ? liczba : dzieci is not null ? "(" + string.Join(",", dzieci) + " )" : "")} ";
        }
        /// <summary>
        /// przechowuje stan przechodzenia przez drzewo
        /// </summary>
        public class StanRacjonalny
        {
            internal int indexWyników, indexLiczb = 0;
            internal List<Zmienna> liczby = new();
            public StanRacjonalny() { }
            internal readonly Dictionary<string, string> Operatory = new()
            { {"ADD","+"},{"SUB","-"},{"MUL","*"},{"DIV","/"} };
            internal class Zmienna(string nazwa, string zawartość, string typZmiennej)
            {
                public readonly string nazwa = nazwa;
                public readonly string zawartość = zawartość;
                public readonly string typZmiennej = typZmiennej;
            }
            internal bool Zawiera(string nazwa) => liczby.Any(x => x.nazwa == nazwa);
            internal string? ZnajdźNazwę(string? nazwa)
            {
                Zmienna? liczba = liczby.Find(x => x.nazwa == nazwa);
                return liczba?.zawartość;
            }
            internal string ZnajdźTypZawartości(string zawartość)
            {
                Zmienna? liczba = liczby.Find(x => x.zawartość == zawartość);
                return liczba is null ? "double" : liczba.typZmiennej;
            }
            /// <summary>
            /// sprawdza czy szukana liczba znajduje się na liście zdefinowanych zmiennych i czy jest zespolona
            /// wyjątkiem jest wartość 'i' , która zawsze zwraca true
            /// </summary>
            /// <param name="nazwaLiczby"></param>
            /// <returns></returns>
            internal bool CzyZespolona(string nazwaLiczby)
            {
                if (nazwaLiczby == "i") return true;
                Zmienna? liczba = liczby.Find(x => x.nazwa == nazwaLiczby);
                liczba ??= liczby.Find(x => x.zawartość == nazwaLiczby);
                if (liczba is not null) return (liczba.typZmiennej == "ComplexNumber" || liczba.typZmiennej == "Imaginary");
                else return !FunkcjePomocnicze.CzyZawieraTylkoCyfry(nazwaLiczby);
            }
            /// <summary>
            /// Zwraca typ liczby
            /// </summary>
            /// <param name="nazwaLiczby"></param>
            /// <returns></returns>
            internal string TypZmiennej(string nazwaLiczby)
            {
                if (nazwaLiczby == "i") return "Imaginary";
                return CzyZespolona(nazwaLiczby) ? "ComplexNumber" : "double";
            }
            internal string CiągZmiennych(bool filtruj = false)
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
        }
    }
}