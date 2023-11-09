using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TestParsera
{
    public static partial class MathProcessing//#TODO zadbać o notację wykładniczą
    {
        //krok pierwszy, rozbicie ciągu na tokeny
        public static (List<string>, List<string>) Tokenizer(string ciągWejściowy)
        {
            ListPrint tokeny = new(), typy = new();
            string buforTokenu = "";
            Typ TypBuforu = Typ.none;
            string ciągWyczyszczony = CleanInput(ciągWejściowy) + '@';
            foreach (char znak in ciągWyczyszczony)
            {
                if (znak == '@')//@ oznacza koniec równania
                {
                    if (buforTokenu != "") tokeny.Add(buforTokenu);
                    break;
                }
                else if (char.IsDigit(znak) || znak == '.')//szuka ciągu liczbowego
                {//dopuszczalna jest tylko jedna kropka, przecinki nie są uznawane!
                    if ((TypBuforu == Typ.słowo && buforTokenu != "") || (znak == '.' && buforTokenu.Contains('.')))
                    {//jeżeli bufor zawiera słowo , lub jest liczbą, która już posiada znak kropki
                     //wpisanie dwóch kropek z rzędu spowoduje powstanie dwóch tokenów liczbowych obok siebie
                     //jeden z nich może być zerem, a ponieważ dwa tokeny liczbowe bez znaku między nimi
                     //wywołują operację mnożenia, całość może zostać zrównana do 0
                        tokeny.Add(buforTokenu);
                        buforTokenu = "";
                    }
                    buforTokenu += znak;
                    TypBuforu = Typ.liczba;
                }
                else if (char.IsAsciiLetter(znak))//szuka ciągu słownego
                {
                    if (TypBuforu == Typ.liczba && buforTokenu != "")
                    {
                        tokeny.Add(buforTokenu);
                        buforTokenu = "";
                    }
                    buforTokenu += znak;
                    TypBuforu = Typ.słowo;
                }
                else
                {
                    if (buforTokenu != "" && znak != '@') tokeny.Add(buforTokenu);
                    tokeny.Add(znak.ToString());
                    buforTokenu = "";
                    TypBuforu = Typ.none;
                }
            }
            foreach (string token in tokeny)
            {
                if (IsNumber(token) || (token.Length == 1 && char.IsLetter(token[0]))) typy.Add("S");
                else if (token.Any(char.IsAsciiLetter)) typy.Add("F");
                else typy.Add(token);
            }
            return (tokeny, typy);
        }
        public static Node BudowaDrzewa(List<string> tokeny, List<string> typy)
        {
            List<Node> Tree = tokeny.Zip(typy, (typ, token) => new Node(token == "S" ? "NUM" : typ, token == "S" ? typ : null)).ToList();
            //foreach (Node expression in Tree) Debug.Write(expression);
            //Debug.Write('\n');
            //tworzy bazę dla drzewa , każdy element staje się instancją Node:
            // type = typ, data = token
            int numerOperacji = 0;
            while (numerOperacji < listaWzorców.Count)
            {
                var wzorce = listaWzorców["wzorzec" + numerOperacji];
                int tempPos = typy.Count;
                Wyrażenie? tempWzorzec = null;
                foreach (var wzorzec in wzorce)
                {
                    List<int> temp = ZnajdźWzorce(typy, wzorzec.wyrażenie);
                    //foreach (int pos in temp) Debug.Write($"{pos} {wzorzec.typ} ");
                    if (temp.Count > 0) Debug.Write('\n');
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
        public static dynamic EwaluacjaDrzewa(Node węzeł, bool abstractMode = false, Dictionary<string, ComplexNumber>? lista = null)
        {
            if (węzeł.children == null)
            {
                if (węzeł.value is not null)
                {

                    if (double.TryParse(węzeł.value.Replace(".", ","), out double ret)) return ret;
                    else if (abstractMode && lista is not null)
                    {
                        try
                        {
                            return lista[węzeł.value];
                        }
                        catch (ArgumentException)
                        {
                            return new ComplexNumber(węzeł.value);
                        }
                    }
                    else return new ComplexNumber(węzeł.value);
                }
                else return 0;
            }
            switch (węzeł.operation)
            {
                case "NUM": return EwaluacjaDrzewa(węzeł.children[0], abstractMode, lista);
                case "ADD": return EwaluacjaDrzewa(węzeł.children[0], abstractMode, lista) + EwaluacjaDrzewa(węzeł.children[1], abstractMode, lista);
                case "SUB": return EwaluacjaDrzewa(węzeł.children[0], abstractMode, lista) - EwaluacjaDrzewa(węzeł.children[1], abstractMode, lista);
                case "MUL": return EwaluacjaDrzewa(węzeł.children[0], abstractMode, lista) * EwaluacjaDrzewa(węzeł.children[1], abstractMode, lista);
                case "DIV": return EwaluacjaDrzewa(węzeł.children[0], abstractMode, lista) / EwaluacjaDrzewa(węzeł.children[1], abstractMode, lista);
                case "NEG": return -EwaluacjaDrzewa(węzeł.children[0], abstractMode, lista);
                case "POW":
                    var numPow0 = TypeCheck(EwaluacjaDrzewa(węzeł.children[0], abstractMode, lista));
                    var numPow1 = TypeCheck(EwaluacjaDrzewa(węzeł.children[1], abstractMode, lista));
                    if (numPow0.Item2)
                        if (numPow1.Item2) return Math.Pow(numPow0.Item1, numPow1.Item1);
                        else return Math.Pow(numPow0.Item1, numPow1.Item1.Re);
                    else
                        if (numPow1.Item2) return numPow0.Item1.Power(numPow1.Item1);
                    else return numPow0.Item1.Power(numPow1.Item1.Re);
                case "ABS":
                    var numAbs = TypeCheck(EwaluacjaDrzewa(węzeł.children[0], abstractMode, lista));
                    if (numAbs.Item2) return Math.Abs(numAbs.Item1);
                    else return numAbs.Item1.Moduł();
                case "FUN":
                    string typ = węzeł.children[0].operation.ToLower();
                    var numFun = TypeCheck(EwaluacjaDrzewa(węzeł.children[1], abstractMode, lista));
                    if (numFun.Item2)
                    {
                        double numD = numFun.Item1;
                        return typ.ToLower() switch
                        {
                            "re" => numD,
                            "im" => 0,
                            "abs" => Math.Abs(numD),
                            "cos" => Math.Cos(numD),
                            "sin" => Math.Sin(numD),
                            _ => 0,
                        };
                    }
                    else
                    {
                        ComplexNumber numC = new(numFun.Item1);
                        return typ switch
                        {
                            "re" => numC.Re,
                            "im" => numC.Im,
                            "mod" or "abs" => numC.Moduł(),
                            "arg" => numC.Argument(),
                            "con" => numC.Sprzężenie(),
                            _ => new ComplexNumber(0, 0),
                        };
                    }
                default: return 0;
            }
        }
    }
    public static partial class MathProcessing//#TODO zadbać o notację wykładniczą
    {
        public static (dynamic, bool) TypeCheck(dynamic com) => (com, com.GetType() == typeof(double));
        public class ListPrint : List<string>
        {
            public override string ToString() => $"({string.Join(",", this)})";
        }
        public class Node
        {
            public List<Node>? children;
            public string? value;
            public string operation;
            public Node(string operation, string? value = null, List<Node>? children = null)
            {
                this.children = children;
                this.value = value;
                this.operation = operation;
            }
            public Node(string operation, List<Node> children, string? value = null)
            {
                this.children = children;
                this.value = value;
                this.operation = operation;
            }
            public override string ToString() => $"{operation} {(value is not null ? value : children is not null ? "(" + string.Join(",", children) + ")" : "")} ";
        }
        private static List<int> ZnajdźWzorce(List<string> lista, List<string> wzorzec)
        {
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
        private readonly static Dictionary<string, List<Wyrażenie>> listaWzorców = new(){
            { "wzorzec0",new(){new(new(){"|","S","|"},"ABS",new(){1}) }},//wykrywa abs
            { "wzorzec1",new(){//wykrywa wyrażenie/a zawarte w funkcji
                new(new(){"F","(","S",")"},"FUN",new(){0,2}),
                new(new(){"F","(","S",",","S",")"},"FUN",new(){0,2,3}),
                new(new(){"F","(","S",",","S",",","S",")"},"FUN",new(){0,2,3,4}),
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
        private class Wyrażenie
        {
            public List<string> wyrażenie;
            public string typ;
            public List<int> maska;
            public Wyrażenie(List<string> wyrażenie, string typ, List<int> maska)
            {
                this.wyrażenie = wyrażenie;
                this.typ = typ;
                this.maska = maska;
            }
            public override string ToString() => $"{typ}";
        }
        private enum Typ { liczba, słowo, none }
        private static bool IsNumber(string str) => str.All(x => char.IsAsciiDigit(x) || x == '.');
        private static string CleanInput(string str)//zostaw tylko znaki ważne dla równania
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
    }
}
