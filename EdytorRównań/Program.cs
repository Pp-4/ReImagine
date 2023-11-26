using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ParserWyrażeń;
using obiekty;
namespace EdytorRównań
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Parser ParserWyrażeń = new();
            ParserWyrażeń.UstawRównanie("2/2");
            Console.WriteLine(ParserWyrażeń.TokenizujTekst());
            Console.WriteLine(ParserWyrażeń.BudujDrzewo());
            //PrzestrzeńTokenu liczba = new("liczba",10,15);
            //PrzestrzeńTokenu dzielenie = new("dzielenie", 30, 4, new() {new(0,9.5),new(0,9.5) });
        }
        /// <summary>
        /// obiekt przechowóje swój typ tokenu, wymiary zajmowane przez siebie oraz pozycje swoich dzieci
        /// wymiary obiektu uwzględniają jedynie wymiary samego obiektu
        /// do obliczenia wymiarów obiektu wraz z dziecmi użyj metody CałePole
        /// </summary>
        abstract class PrzestrzeńTokenu
        {
            internal string TypTokenu = "";
            internal Point RozmiarWew = new(0,0);
            internal List<Point>? ŚrodkiDzieci;
            internal abstract dynamic RozmiarWeW();
            /// <summary>
            /// Oblicza pozycję min,max obszaru w którym zawarty obszar tokenu oraz jego dzieci
            /// </summary>
            /// <param name="WymiaryDzieci">Wymiary dzeci tokenu</param>
            /// <returns>Pozycję lewego dolnego oraz prawego gónego wierzchołka obszaru</returns>
            /// <exception cref="Exception">Lista wymiarów dzieci jest mniejsza od listy dzieci</exception>
            internal Point RozmiarZew(List<Point>? WymiaryDzieci = null)
            {
                if (this.ŚrodkiDzieci == null || WymiaryDzieci == null) return this.RozmiarWew;
                if (ŚrodkiDzieci.Count > WymiaryDzieci.Count) throw new Exception("Podana lista zawiera za mało elementów!");
                (Point min, Point max) = PozycjaZeŚrodkaIWymiarów(this.RozmiarWew, new(0, 0));
                List<Point> listaPozycji = new() { min, max };
                foreach (var (Wymiar, Second) in WymiaryDzieci.Zip(ŚrodkiDzieci))
                {
                    (min, max) = PozycjaZeŚrodkaIWymiarów(Wymiar, Second);
                    listaPozycji.Add(min);
                    listaPozycji.Add(max);
                }
                min.x = listaPozycji.Min(x => x.x);
                min.y = listaPozycji.Min(y => y.y);
                max.x = listaPozycji.Max(x => x.x);
                max.y = listaPozycji.Max(y => y.y);
                return ŚrodekIWymiaryZPozycji(min,max).odległości;
            }
            /// <summary>
            /// Oblicza pozycje dwóch punktów z ich odległości x,y oraz punktu środkowego między nimi
            /// </summary>
            /// <param name="Rozmiar">Odlegości x oraz y między dwoma punktami</param>
            /// <param name="Środek">Punkt środkowy między dwoma punktami</param>
            /// <returns>Pozycje obu punktów</returns>
            private static (Point min, Point max) PozycjaZeŚrodkaIWymiarów(Point Rozmiar, Point Środek)
            {
                Point temp = Rozmiar / 2;
                return (Środek - temp, Środek + temp);
            }
            /// <summary>
            /// Oblicza środek między punktami oraz odległości x,y między nimi
            /// </summary>
            /// <param name="min">Pierszy punkt</param>
            /// <param name="max">Drugi punkt</param>
            /// <returns>Tupla środka oraz odelgłości</returns>
            private static (Point środek, Point odległości) ŚrodekIWymiaryZPozycji(Point min, Point max)
            {
                return ((min + max) / 2, max - min);
            }
        }
        class TokenDzielenie : PrzestrzeńTokenu
        {
            internal TokenDzielenie() {
                TypTokenu = "dzielenie";
                //RozmiarWeW = new(0, 0);
            }
            internal override dynamic RozmiarWeW()
            {
                throw new NotImplementedException();
            }
        }
    }
}