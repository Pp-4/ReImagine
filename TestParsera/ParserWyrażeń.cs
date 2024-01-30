using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Emit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using ReImagine.Obiekty;
using System.Diagnostics;

namespace ParserWyrażeń
{
    internal static class Rozszerzenia
    {
        internal static string ListPrint(this List<string>? lista) => lista is not null ? $" {string.Join(" , ", lista)} " : "";
    }
    /// <summary>
    /// Klasa zajmująca się parsowaniem,kompilowaniem oraz obliczaniem wyrażeń
    /// </summary>
    public class Parser
    {
        internal string? równanie;//                            Etap 0
        internal List<string>? tokeny, typy;//                  Etap 1
        internal Node? drzewoWyrażeń;//                         Etap 2
        internal StanRacjonalny? stan;//                        Etap 3
        public Dictionary<string, ComplexNumber>? zmienne;//    Etap 3
        internal string? kodJądra, całyKod;//                   Etap 3 , Etap 4
        public bool debug = false;
        public Dictionary<string, string> typyZmiennych = new();
        public Parser(string? tekst = null) { if (tekst is not null) równanie = tekst; }
        public void UstawRównanie(string? równanie) => this.równanie = równanie;
        public string? TekstRównaia() => this.równanie;
        /// <summary>
        /// Rozbija tekst na tokeny
        /// używa kropki jako separatora części po przecinku
        /// </summary>
        /// <param name="tekst">tekst do rozbicia na tokeny</param>
        /// <returns>lista string tokenów oraz lista string typów</returns>
        public (List<string>, List<string>) TokenizujTekst(string? tekst = null)
        {//Rozbija tekst na tokeny
            tekst ??= this.równanie is null ? "" : this.równanie;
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
            Debug.WriteLine(FunkcjePomocnicze.Formatuj(tokeny));
            Debug.WriteLine(FunkcjePomocnicze.Formatuj(typy));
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
            Debug.WriteLine(FunkcjePomocnicze.Formatuj(Tree));
            return Tree[0];
        }

        /// <summary>
        /// rekurencyjnie buduje jądro kodu do kompilacji
        /// </summary>
        /// <param name="Drzewo">Drzewo wyrażeń do przeszukania</param>
        /// <param name="Root">oznacza początek drzewa , nie ruszać</param>
        /// <returns>tekst zawierający jądro kodu oraz listę potrzebnyych zmiennych, lista nie zawiera żadnych oblicznonych wartości</returns>
        public (string, Dictionary<string, ComplexNumber>?) TwórzJądro(Node? drzewoWyrażeń = null, bool Root = true)
        {// TODO niektóre operacje nie zwracaja prawidłowych typów, cała funkcja jest do poprawy
            drzewoWyrażeń ??= this.drzewoWyrażeń;
            if (drzewoWyrażeń is null) return ("Błąd! Brak drzewa wyrażeń !", this.zmienne);
            typy ??= this.typy is null ? new() : this.typy;
            string przesunięcie = "           ";
            string? temp = "warość począkowa\n";
            int stanPól = (drzewoWyrażeń.dzieci is not null ? 2 : 0) + (drzewoWyrażeń.liczba is not null ? 1 : 0) + (drzewoWyrażeń.operacja is not null ? 4 : 0);
            if (Root)
            {
                stan = new StanRacjonalny();
                kodJądra = "";
                zmienne = new();
                typyZmiennych = new();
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
                        if (temp is null && drzewoWyrażeń.liczba is not null)
                        {
                            string nazwaZmiennej = $"l{stan.indexLiczb++}";
                            string typZmiennej = stan.TypZmiennej(drzewoWyrażeń.liczba);
                            if (typZmiennej != "double")
                                zmienne.Add(drzewoWyrażeń.liczba, new(0, 0));
                            temp = nazwaZmiennej;
                            if (typZmiennej == "Imaginary") //liczbę zespoloną można utworzyć z części urojonej "i" , która nie posiada żadnej wartości
                                //kodJądra += $"{przesunięcie}ComplexNumber {nazwaZmiennej} = new(\"{drzewoWyrażeń.liczba}\");\n";
                                kodJądra += $"{przesunięcie}ComplexNumber {nazwaZmiennej} = new(0,1);\n";
                            else kodJądra += $"{przesunięcie}{typZmiennej} {nazwaZmiennej} = {drzewoWyrażeń.liczba};\n";
                            stan.liczby.Add(new(drzewoWyrażeń.liczba, nazwaZmiennej, typZmiennej));
                            if (!typyZmiennych.ContainsKey(nazwaZmiennej)) typyZmiennych.Add(nazwaZmiennej, typZmiennej);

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
                            (string nazwaFunkcji, typWyniku, string klasa) = FunkcjePomocnicze.ZnajdźKontekstFunkcji(z1zn[0], z1zn.Skip(1).ToList(), typyZmiennych);
                            bool pustaKlasa = klasa == "";
                            PrawaStrona = $"{klasa}{(pustaKlasa ? z1zn[1] : "")}.{nazwaFunkcji}({string.Join(",", z1zn.Skip(pustaKlasa ? 2 : 1))});\n";
                            break;
                        case "NUM"://obsługa nawiasów
                            typWyniku = z1zn.Any(stan.CzyZespolona) ? "ComplexNumber" : "double";
                            PrawaStrona = $"{z1zn[0]};\n";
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
                    if (!typyZmiennych.ContainsKey(LewaStrona)) typyZmiennych.Add(LewaStrona, typWyniku);
                    temp = LewaStrona;
                }
                if (Root)
                {
                    //kodJądra += $"{przesunięcie}return output;";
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

        /// <summary>
        /// rekurencyjnie buduje jądro kodu do kompilacji
        /// </summary>
        /// <param name="Drzewo">Drzewo wyrażeń do przeszukania</param>
        /// <param name="Root">oznacza początek drzewa , nie ruszać</param>
        /// <returns>tekst zawierający jądro kodu oraz listę potrzebnyych zmiennych, lista nie zawiera żadnych oblicznonych wartości</returns>
        public static string PomocOtoczki(Dictionary<string, ComplexNumber> zmienne, string zmienna)
        {
            List<string> list = new();
            foreach (string key in zmienne.Keys)
            {
                list.Add(key != zmienna ? key : "(ComplexNumber)macierzPunktów[i, j]");
            }
            return string.Join(",", list);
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
                if (nazwa != "Z" && !nazwa.Any(char.IsDigit)) deklarowaneZmienne += $"{przesunięcie}{nazwa} = słownikZmiennych[\"{nazwa}\"];\n";
                zmienneDoPojIter.Add($"słownikZmiennych[\"{nazwa}\"]");
            }
            //string wynik = $"using System;\nnamespace TestParsera {{\n public partial class Jądro {{\n  private static {typZwracany} Kernel({nazwyZmiennych}) {{\n{kod}\n  }}\n";
            //wynik += $"  public static {typZwracany} NazwaMetody(ComplexNumber[] zmienne) {{\n   return Kernel({nazwyZmiennych});\n  }}\n }}\n}}";
            string kod = $@"using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static System.Threading.Tasks.Parallel;
{(debug ? "using System.Diagnostics;" : "")}
using ReImagine.Obiekty;
using ComplexMath;

namespace {typeof(Parser).Namespace}
{{
  public partial class Jądro
  {{
    public static int Iteracja({TypyPlusNazwy}, int ilośćIteracji)
    {{
      int iteracje = 0;
      while (iteracje < ilośćIteracji)
      {{
{kodJądra}
        Z = output;
        iteracje++;
        if (Z.Moduł() > 4) return iteracje;
      }}
      return -1;
    }}
    public static void Pętla(Dictionary<string, ComplexNumber> słownikZmiennych, int ilośćIteracji, Point[,]? macierzPunktów, double[,] czasyUcieczki, bool trybJulii)
    {{
      if(macierzPunktów is not null)
      {{
        int szerokość = macierzPunktów.GetLength(0);
        int wysokość = macierzPunktów.GetLength(1);
        {(debug ? "foreach (var element in słownikZmiennych) Debug.WriteLine($\"{element.Key} {element.Value}\");" : "")}    
        {deklarowaneZmienne}
        if (trybJulii)
        {{
          C = słownikZmiennych[""C""];
          Parallel.For(0, szerokość, i =>
          {{
            Parallel.For(0, wysokość, j =>
            {{
              czasyUcieczki[i, j] = Iteracja({PomocOtoczki(zmienne,"Z")}, ilośćIteracji);
            }});
          }});
        }}
        else
        {{
          Z = new(0,0);
          Parallel.For(0, szerokość, i =>
          {{
            Parallel.For(0, wysokość, j =>
            {{
              C = (ComplexNumber)macierzPunktów[i, j];          
              czasyUcieczki[i, j] = Iteracja({PomocOtoczki(zmienne, "C")}, ilośćIteracji);
            }});
          }});
        }}
      }}
    }}
  }}
}}
";
            this.całyKod = kod;
            return kod;
        }

        /// <summary>
        /// Kompiluje jądro wraz z otoczką do postaci wykonywalnej
        /// </summary>
        /// <param name="diagnostyka"></param>
        /// <param name="całyKod"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public Assembly KompilujRównanie(bool diagnostyka = false, string? całyKod = null)
        {//Tworzy gotowe równanie matematyczne do wykonania
            całyKod ??= this.całyKod;
            if (całyKod is null) throw new Exception("Błąd! Brak kodu !");
            var syntaxTree = CSharpSyntaxTree.ParseText(całyKod, new CSharpParseOptions(LanguageVersion.CSharp10));
            string assemblyName = "KernelObliczeniowy";
            var symbolsName = Path.ChangeExtension(assemblyName, "pdb");
            string? basePath = Path.GetDirectoryName(typeof(System.Runtime.GCSettings).GetTypeInfo().Assembly.Location);
            string? selfPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (diagnostyka) System.Diagnostics.Debug.WriteLine(syntaxTree);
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
                    Path.Combine(selfPath, "Parser.dll"),
                    Path.Combine(selfPath, "Obiekty.dll"),
                    Path.Combine(selfPath, "ComplexMath.dll")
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
                var compilation = CSharpCompilation.Create(assemblyName, new[] { syntaxTree }, executableReferences, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
                using var memoryStream = new MemoryStream();
                using var symbolsStream = new MemoryStream();
                var emitOptions = new EmitOptions(
                    debugInformationFormat: DebugInformationFormat.PortablePdb,
                    pdbFilePath: symbolsName);
                EmitResult compilationResult = compilation.Emit(
                    peStream: memoryStream,
                    pdbStream: symbolsStream,
                    options: emitOptions);
                //kompilacja dll

                if (diagnostyka) foreach (var diagnostic in compilationResult.Diagnostics) System.Diagnostics.Debug.WriteLine(diagnostic);
                if (compilationResult.Success)
                {
                    memoryStream.Seek(0, SeekOrigin.Begin);
                    AssemblyLoadContext assemblyContext = new("KernelObliczeniowy", true);
                    Assembly assembly = assemblyContext.LoadFromStream(memoryStream);
                    //załadowanie dll do pamięci
                    //zlokalizowanie metody do wywołania
                    //załadowanie dll do pamięci
                    //zlokalizowanie metody do wywołania
                    //TODO tu również trzeba sprawdzić namespace
                    return assembly;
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
}