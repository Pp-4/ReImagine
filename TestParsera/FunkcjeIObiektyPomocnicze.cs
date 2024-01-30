using System.Text.RegularExpressions;

namespace ParserWyrażeń
{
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
            if (nazwaLiczby.ToLower() == "i") return "Imaginary";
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
    /// <summary>
    /// Funkcje pomagające przy parsowaniu
    /// </summary>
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
        /// <param name="szukaneZmienne">lista typów parametrów, na których zostanie uruchomiona funkcja</param>
        /// <returns>poprawna nazwa funkcji,typ wyniku funkcji, nazwa klasy</returns>
        /// <exception cref="Exception">pusta lista parametrów</exception>
        [Obsolete]
        static internal (string, string, string) ZnajdźKontekstFunkcji(string nazwaFunkcji, List<string> szukaneZmienne, Dictionary<string,string> słownikZmiennych)
        {
            string nazwaKlasyOblZesp = "Complex", nazwaKlasyOblRzecz = "Math";
            if (szukaneZmienne.Count < 1) throw new Exception("Wymagane podanie co najmniej jednego typu parametru!");
            string klasaOperacji, typOperacji;
            string poprawnaNazwa = nazwaFunkcji.ToLower() switch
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
                "cot" => "Cot",
                "ctg" => "Cot",
                "ctan" => "Cot",
                "sin" => "Sin",
                "asin" => "Asin",
                "acos" => "Acos",
                "atan" => "Atan",
                "actan" => "Atanh",
                "rabs" => "Rabs",
                "iabs" => "Iabs",
                "pow" =>  "Pow",    
                "sqrt" => "Sqrt",
                "abs" => "Abs", 
                "mod" => "Mod",
                "min" => "Min",
                "max " => "Max",
                "equal" => "Equals",
                "eql" => "Equals",
                "less" => "Less",
                "more" => "More",
                _ => ""
            };
            switch (poprawnaNazwa)
            {
                case "Sprzężenie":
                    typOperacji = "ComplexNumber";
                    klasaOperacji = "";
                    break;
                case "Moduł":
                case "Argument":
                    typOperacji = "double";
                    klasaOperacji = "";
                    break;
                case "Real":
                case "Img":
                    typOperacji = "double";
                    klasaOperacji = "";
                    break;
                case "Pow":
                case "Sqrt":
                case "Abs":
                case "Rabs":
                case "Iabs":
                case "Mod":
                case "Min":
                case "Max ":
                    typOperacji = "ComplexNumber";
                    klasaOperacji = typOperacji == "ComplexNumber" ? nazwaKlasyOblZesp : nazwaKlasyOblRzecz;
                    break;
                case "Cos"://typ wyjścioy taki jak typ wejściowy
                case "Tan":
                case "Cot":
                case "Sin":
                case "Asin":
                case "Acos":
                case "Atan":
                case "Acot":
                    typOperacji = NajwyższyTypParametrów(szukaneZmienne, słownikZmiennych);
                    klasaOperacji = typOperacji == "ComplexNumber" ? nazwaKlasyOblZesp : nazwaKlasyOblRzecz;
                    break;
                case "Equals":
                case "Less":
                case "More":
                    typOperacji = "bool";
                    klasaOperacji = NajwyższyTypParametrów(szukaneZmienne, słownikZmiennych) == "ComplexNumber" ? nazwaKlasyOblZesp : nazwaKlasyOblRzecz;
                    break;
                default: throw new Exception("Nie znaleziono funkcji o takiej nazwie!");
            }
            return (poprawnaNazwa, typOperacji, klasaOperacji);
        }
        /// <summary>
        /// zwraca najwyży hierarchią typ parametru
        /// </summary>
        /// <param name="nazwyZmiennych">lista parametrów</param>
        /// <returns>typ parametru</returns>
        static string NajwyższyTypParametrów(List<string> nazwyZmiennych, Dictionary<string,string> słownikZmiennych)
        {
            List<int> hierarhia = new();
            foreach (string nazwa in nazwyZmiennych)
            {
                string typ = słownikZmiennych[nazwa];
                hierarhia.Add((typ == "ComplexNumber" || typ == "Imaginary") ? 2 : (typ == "double" || typ == "integer") ? 1 : 0);
            }
            return hierarhia.Max() == 2 ? "ComplexNumber" : "double";
        }
        public static string Formatuj<T>(List<T> lista) => string.Join(",", lista);
    }
}
