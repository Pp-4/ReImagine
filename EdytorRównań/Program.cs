using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ParserWyrażeń;
using obiekty;

namespace edytorRównań
{
    internal class Program
    {
        static void Main()
        {
            //Parser ParserWyrażeń = new();
            //ParserWyrażeń.UstawRównanie("2/2");
            //Console.WriteLine(ParserWyrażeń.TokenizujTekst());
            //Console.WriteLine(ParserWyrażeń.BudujDrzewo());
            Token liczba = new Znak();
            Token token = new Dzielenie(liczba,liczba);
            Console.ReadKey();
            //PrzestrzeńTokenu liczba = new("liczba",10,15);
            //PrzestrzeńTokenu dzielenie = new("dzielenie", 30, 4, new() {new(0,9.5),new(0,9.5) });
        }
        
    }
    abstract public class Token
    {
        public string typTokenu;//określa typ tokenu
        public Point? rozmiarWew;//rozmiar tokenu bez uwzględnienia dzieci
        public Point? rozmiarZew;//rozmiar tokenu po uwzględnieniu dzieci
        public List<Token>? dzieci;
        public Point? przesunięcie; //wartość nadana przez rodzica, modyfikator końcowy dla LDPG

        internal double minimalnaSzerokość;
        internal double minimalnaWysokość;
        internal double odstępPionowy;
        internal double odstępPoziomy;

        public abstract Point RozmiarWew();//ustala przestrzeń zajmowaną przez siebie
        public virtual Point RozmiarZew() => RozmiarWew();//ustala przestrzeń zajmowaną przez siebie oraz dzieci
        public Token(params Token[] dzieci)
        {
            if (dzieci is not null) {
                this.dzieci = new();
                foreach (Token dziecko in dzieci) this.dzieci.Add(dziecko);
            }
            typTokenu = "";
        }

    }
    public class Dzielenie : Token
    {
        public Dzielenie(Token licznik, Token mianownik)
        {
            minimalnaSzerokość = 50;
            minimalnaWysokość = 20;
            odstępPionowy = 10;
            odstępPoziomy = 20;
            this.dzieci = new() { licznik, mianownik };
            this.typTokenu = "dzielenie";
        }
        public override Point RozmiarZew()
        {//rozmiar zew działa na własnym LDPG połączonym z LDPG+przesunięcie dzieci
            if (rozmiarZew is not null) return rozmiarZew;
            if (dzieci is not null)
            {
                Point temp;
                temp = RozmiarWew() / 2;
                Point przesunięcie = new(0, ((Math.Abs(dzieci[0].RozmiarZew().y) + this.rozmiarWew.y) / 2) + this.odstępPionowy);
                dzieci[0].przesunięcie = przesunięcie;
                przesunięcie = new(0, ((Math.Abs(dzieci[1].RozmiarZew().y) + this.rozmiarWew.y) / -2) + this.odstępPionowy);
                dzieci[1].przesunięcie = przesunięcie;
                List<Point> listaLDPG = new() { temp,-temp };

                foreach (Token dziecko in dzieci)
                {
                    temp = dziecko.RozmiarZew() / 2;
                    listaLDPG.Add(temp + dziecko.przesunięcie);
                    listaLDPG.Add(-temp + dziecko.przesunięcie);
                }
                double minx, miny, maxx, maxy = 0;
                minx = listaLDPG.Min(LD => LD.x);
                miny = listaLDPG.Min(LD => LD.y);
                maxx = listaLDPG.Max(PG => PG.x);
                maxy = listaLDPG.Max(PG => PG.y);
                rozmiarZew = new(maxx - minx, maxy - miny);
                return rozmiarZew;
            }
            else return RozmiarWew();
        }
        public override Point RozmiarWew()
        {
            if(rozmiarWew is not null) return rozmiarWew;
            if (dzieci is null || dzieci.Count<2) return new(minimalnaSzerokość, minimalnaWysokość);
            rozmiarWew =  new(Math.Max(dzieci.Max(x => x.RozmiarZew().x) + odstępPoziomy, minimalnaSzerokość), minimalnaWysokość);
            return rozmiarWew;
        }
    }
    public class Znak : Token
    {
        string? tekst;
        public Znak(string? zawartość = null)
        {
            typTokenu = "liczba";
            tekst = zawartość;
            minimalnaSzerokość = 30;
            odstępPoziomy = 10;
            minimalnaWysokość = 50;
            rozmiarWew = RozmiarWew();
            rozmiarZew = RozmiarZew();
        }
        public override Point RozmiarWew() {
            if (rozmiarWew is not null) return rozmiarWew;
            tekst ??= "";
            double szeroskoć = tekst.Length * (minimalnaSzerokość + odstępPoziomy) - odstępPoziomy;
            rozmiarWew = new Point(Math.Max(szeroskoć,minimalnaSzerokość),minimalnaWysokość);
            return rozmiarWew;
        }
    }
    public class DaneTokenu {
        public Point wymZew;
        public Point przesunięcie;
        public string id;
        public DaneTokenu(Point wymZew,Point przesunięcie, string id) {
            this.wymZew = wymZew;
            this.przesunięcie = przesunięcie;
            this.id = id;
        }
    }
}