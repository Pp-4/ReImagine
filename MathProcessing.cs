using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Runtime.CompilerServices;
using System.Diagnostics;

namespace ReImagine
{
    public static partial class MathProcessing//#TODO zadbać o notację wykładniczą
    {
        public static (List<string>, List<string>) Tokenizer(string ciągWejściowy)
        {
            List<string> tokeny = new(), typy = new();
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
                if (IsNumber(token) || token == "i") typy.Add("S");
                else if (token.Any(char.IsAsciiLetter)) typy.Add("F");
                else typy.Add(token);
            }
            return (tokeny, typy);
        }
        public static Node TreeBuilder(List<string> tokeny, List<string> typy) {
            List<Node> Tree = tokeny.Zip(typy, (typ, token) => new Node(token == "S" ? "NUM" : typ, token == "S" ? typ : null)).ToList();
            foreach (Node expression in Tree) Debug.Write(expression);
            Debug.Write('\n');
            //tworzy bazę dla drzewa , każdy element staje się instancją Node:
            // type = typ, data = token
            int numerOperacji = 0;
            while (numerOperacji < listaWzorców.Count) {
                var wzorce = listaWzorców["wzorzec" + numerOperacji];
                int tempPos = typy.Count;
                Wyrażenie? tempWzorzec = null;
                foreach (var wzorzec in wzorce) {
                    List<int> temp = ZnajdźWzorce(typy, wzorzec.wyrażenie);
                    foreach (int pos in temp) Debug.Write($"{pos} {wzorzec.typ} ");
                    if (temp.Count > 0) Debug.Write('\n');
                    if (temp.Count > 0 && temp[0] < tempPos)
                        (tempPos, tempWzorzec) = (temp[numerOperacji != 3 ? 0 : ^1], wzorzec);
                }
                if (tempWzorzec is not null)
                {
                    List<Node> tempList = new();
                    foreach (int pos in tempWzorzec.maska) tempList.Add(Tree[tempPos + pos]);
                    Node tempNode = new(tempWzorzec.typ,tempList);
                    foreach (var element in tempWzorzec.wyrażenie) {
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
    }
    public static partial class MathProcessing//#TODO zadbać o notację wykładniczą
    {
        public class Node {
            public List<Node>? sub;
            public string? data;
            public string type;
            public Node(string type, string? data = null,List<Node>? sub = null)
            {
                this.sub = sub;
                this.data = data;
                this.type = type;
            }
            public Node(string type, List<Node> sub, string? data = null)
            {
                this.sub = sub;
                this.data = data;
                this.type = type;
            }
            public override string ToString() => $"{type} {(data is not null ?data:sub is not null? "("+string.Join(",",sub)+")":"")} ";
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
                new(new(){"F","(","S","S",")"},"FUN",new(){0,2,3}),
                new(new(){"F","(","S", "S", "S",")"},"FUN",new(){0,2,3,4}),
                new(new(){"S",".","F","(",")"},"FUN",new(){0,2})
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
            }},
            { "wzorzec6",new(){new(new(){"S",".","S"},"ATR",new(){0,2}) }},//wykrywa atrybut
        };
        internal class Wyrażenie {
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