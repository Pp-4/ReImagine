using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ParserWyrażeń;
using obiekty;
using static System.Math;
namespace edytorRównań
{
    abstract public class Token
    {
        public string typTokenu;//określa typ tokenu
        public Point wymiary;//określa wymiary tokenu
        public Point pozycja;
        public List<Token>? dzieci;
        public string wartość;
        public Token(params Token[] dzieci)
        {
            wymiary = new();
            pozycja = new();
            typTokenu = "";
            wartość = "";
            if (dzieci != null)
            {
                this.dzieci = dzieci.ToList();
            }
        }
        public void PrzesuńPozycję(Point przesunięcie, bool PrzesunięcieOdwrotne = false)
        {
            if (PrzesunięcieOdwrotne) pozycja = przesunięcie - pozycja;
            else pozycja += przesunięcie;
            if (dzieci is not null)
            {
                foreach (Token t in dzieci) t.PrzesuńPozycję(przesunięcie, PrzesunięcieOdwrotne);
            }
        }
        public Point WymiaryŁączne()
        {
            List<Point> temp = new() { wymiary };
            if (dzieci is not null)
            {
                foreach (Token token in dzieci)
                {
                    temp.AddRange(PozycjeZWymiarów(token.wymiary, token.pozycja));
                }
            }
            Point wymiaryŁączne = new(temp.Max(x => x.x) - temp.Min(x => x.x), temp.Max(x => x.y) - temp.Min(x => x.y));
            return wymiaryŁączne;
        }
        private List<Point> PozycjeZWymiarów(Point wymiary, Point pozycja)
        {
            Point temp1 = new(1, -1);
            Point temp2 = new(1, -1);
            return new() { (-wymiary / 2) + pozycja, (temp1 * wymiary / 2) + pozycja, (wymiary / 2) + pozycja, (temp2 * wymiary / 2) + pozycja };
        }

    }
    public class Mnożenie : Token
    {
        public Mnożenie(Token liczba1, Token liczba2)
        {
            dzieci = new() { liczba1, liczba2 };
            wartość = "*";
            wymiary = new(20, 20);
        }
    }
    public class Dzielenie : Token
    {
        public Dzielenie(Token liczba1, Token liczba2)
        {
            dzieci = new() { liczba1, liczba2 };
            wartość = "--";
        }
    }
    public class Liczba : Token
    {
        public Liczba(string wartosć = "0")
        {
            this.wartość = wartosć;
            wymiary = new(wartosć.ToString().Length * 30, 50);
        }
    }
    public class DaneTokenu
    {
        public Point wymiary;
        public Point pozycja;
        public string id;
        public DaneTokenu(Point wymZew, Point przesunięcie, string id)
        {
            this.wymiary = wymZew;
            this.pozycja = przesunięcie;
            this.id = id;
        }
    }
}