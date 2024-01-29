using ParserWyrażeń;
using ReImagine.Obiekty;
using static System.Math;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Collections.Generic;
using System.Linq;
using Point = ReImagine.Obiekty.Point;
using System;
namespace ReImagine
{
    public enum TypTokenu
    {
        Root,
        Liczba,
        Operacja,
    }
    abstract public class Token(params Token[] dzieci)
    {
        public const double skala = 5;
        public TypTokenu typTokenu = TypTokenu.Root;
        public Point wymiary = new();                   //określa wymiary tokenu
        public Point pozycja = new();
        public Token? rodzic = null;
        public List<Token> dzieci = dzieci.ToList();
        public string wartość = "";
        public List<Point> kształt = new() { new(0, 0) };
        public bool fokus = false;//fokus może mieć tylko jeden element
        public int karetka = -1;
        public string adres = "0";

        public Token Korzeń()
        {
            return rodzic is null ? this : rodzic.Korzeń();
        }
        public void UstawAdresy()
        {
            for (int i = 0; i < dzieci.Count; i++)
            {
                dzieci[i].adres = adres + i.ToString();
                dzieci[i].UstawAdresy();
            }
        }
        public Token ZnajdźPoTokenie(string adres)
        {
            return adres.Length > 1 ? dzieci[adres[1..][0] - '0'].ZnajdźPoTokenie(adres[1..]) : this;
        }
        public string? ZnajdźPoFokusie()
        {
            if (fokus) return this.adres;
            foreach (Token t in dzieci)
            {
                string? temp = t.ZnajdźPoFokusie();
                if (temp is not null) return temp;
            }
            return null;
        }
        public Token? NajbliższaLiczba() {//zwracja token będący liczbą lub null jeżeli nie znaleziono
            if (GetType() == typeof(Liczba)) return this;
            foreach (Token t in dzieci) {
                if (t.NajbliższaLiczba() != null) return t.NajbliższaLiczba();
            }
            return null;
        }
        public void ResetPozycji()
        {
            foreach (Token t in this.dzieci) t.ResetPozycji();
            this.pozycja = new();
        }
        public override string ToString() => wartość;
        public void WyłFokus()
        {
            this.fokus = false;
            foreach (Token token in this.dzieci) token?.WyłFokus();
        }
        public void Relacje()
        {
            for (int i = 0; i < this.dzieci.Count; i++)
            {
                this.dzieci[i].rodzic = this;
                this.dzieci[i].adres = i.ToString();
            }
        }
        public (Point lewo, Point prawo) PrzesunięcieMnożenia()
        {
            if (dzieci.Count != 2) throw new Exception("Nieprawidłowa ilość dzieci dla tej operacji!");
            Point lewo = new((Abs(dzieci[0].WymiaryŁączne().x) + Abs(wymiary.x)) / 2 + (1 * skala), 0);
            Point prawo = new((Abs(dzieci[1].WymiaryŁączne().x) + Abs(wymiary.x)) / 2 + (1 * skala), 0);
            return (-lewo, prawo);
        }
        public (Point lewo, Point prawo) PrzesunięciePotęgowania()
        {
            if (dzieci.Count != 2) throw new Exception("Nieprawidłowa ilość dzieci dla tej operacji!");
            Point podstawa = new((Abs(dzieci[0].WymiaryŁączne().x)) / 2 + (1 * skala), dzieci[0].wymiary.y / 2);
            Point wykładnik = (dzieci[1].WymiaryŁączne() + new Point(0, -dzieci[0].wymiary.y)) / 2;
            return (-podstawa, wykładnik);
        }
        public (Point góra, Point dół) PrzesunięcieDzielenia()
        {
            WymiaryDzielenia();
            if (dzieci.Count != 2) throw new Exception("Nieprawidłowa ilość dzieci dla tej operacji!");
            Point góra = new(0, (Abs(dzieci[0].WymiaryŁączne().y) + Abs(wymiary.y)) / 2 + (1 * skala));
            Point dół = new(0, (Abs(dzieci[1].WymiaryŁączne().y) + Abs(wymiary.y)) / 2 + (1 * skala));
            return (góra, -dół);
        }

        public void WymiaryDzielenia()
        {
            if (GetType() != typeof(Dzielenie)) throw new Exception("Tej operacji można użyć tylko dla dzielenia!");
            wymiary = new(Max(dzieci[0].WymiaryŁączne().x, dzieci[1].WymiaryŁączne().x) + 2 * skala, 2 * skala);
            kształt = new() { new(0, 0), new(0, wymiary.y / 2), new(wymiary.x, wymiary.y / 2), new(wymiary.x, 0), new(0, 0) };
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

            if (dzieci is null || dzieci.Count < 1) return wymiary;
            else
            {
                List<Point> temp = new() { wymiary };
                foreach (Token token in dzieci)
                {
                    temp.AddRange(PozycjeZWymiarów(token.WymiaryŁączne(), token.pozycja));
                }
                Point wymiaryŁączne = new(temp.Max(x => x.x) - temp.Min(x => x.x), temp.Max(x => x.y) - temp.Min(x => x.y));
                return wymiaryŁączne;
            }
        }

        private static List<Point> PozycjeZWymiarów(Point wymiary, Point pozycja)
        {
            Point temp1 = new(1, -1);
            Point temp2 = new(1, -1);
            return new() { (-wymiary / 2) + pozycja, (temp1 * wymiary / 2) + pozycja, (wymiary / 2) + pozycja, (temp2 * wymiary / 2) + pozycja };
        }

    }
    public class Root : Token
    {
        public Root(Token? liczba1 = null)
        {
            dzieci = new() { liczba1 ?? new Liczba("",true) };
            wartość = "root";
            wymiary = new();
            Relacje();
        }
        public override string ToString() => $"{dzieci[0]}";
    }
    public class OperacjaPozioma : Token
    {
        public OperacjaPozioma(Token? liczba1 = null, Token? liczba2 = null)
        {
            dzieci = new() { liczba1 ?? new Liczba(""), liczba2 ?? new Liczba("") };
            wartość = "Poziom";
            wymiary = new(2 * skala, 2 * skala);
            typTokenu = TypTokenu.Operacja;
            Relacje();

        }
        public override string ToString() => $"{dzieci[0]}{wartość}{dzieci[1]}";
    }
    public class Odejmowanie : OperacjaPozioma
    {
        private readonly List<Point> points = new() { new(0, 0), new(0, 1), new(2, 1), new(2, 0), new(0, 0) };
        public Odejmowanie(Token liczba1, Token liczba2) : base(liczba1, liczba2)
        {
            wartość = "-";
            wymiary = new(2 * skala, 1 * skala);
            kształt = points.Select(x => x * skala).ToList(); ;
        }

        public Odejmowanie()
        {
            wartość = "-";
            wymiary = new(2 * skala, 1 * skala);
            kształt = points.Select(x => x * skala).ToList(); ;
        }
    }
    public class Potęgowanie : OperacjaPozioma
    {
        public Potęgowanie(Token liczba1, Token liczba2) : base(liczba1, liczba2)
        {
            wartość = "^";
            wymiary = new(0, 0);
        }

        public Potęgowanie()
        {
            wartość = "^";
            wymiary = new(0, 0);
        }
    }
    public class Dodawanie : OperacjaPozioma
    {
        private readonly List<Point> points = new() { new(0, 2 / 3d), new(0, 4 / 3d), new(2 / 3d, 4 / 3d), new(2 / 3d, 2), new(4 / 3d, 2), new(4 / 3d, 4 / 3), new(2, 4 / 3d), new(2, 2 / 3d), new(4 / 3d, 2 / 3d), new(4 / 3d, 0), new(2 / 3d, 0), new(2 / 3d, 2 / 3d), new(0, 2 / 3d) };
        public Dodawanie(Token liczba1, Token liczba2) : base(liczba1, liczba2)
        {
            wartość = "+";
            kształt = points.Select(x => x * skala).ToList(); ;
        }
        public Dodawanie()
        {
            wartość = "+";
            kształt = points.Select(x => x * skala).ToList(); ;
        }
    }
    public class Mnożenie : OperacjaPozioma
    {
        private readonly List<Point> points = new() { new(2 / 3d, 0), new(0, 2 / 3d), new(0, 4 / 3d), new(2 / 3d, 2), new(4 / 3d, 2), new(2, 4 / 3d), new(2, 2 / 3d), new(4 / 3d, 0), new(2 / 3d, 0) };
        public Mnożenie(Token liczba1, Token liczba2) : base(liczba1, liczba2)
        {
            wartość = "*";
            kształt = points.Select(x => x * skala).ToList();
        }

        public Mnożenie()
        {
            wartość = "*";
            kształt = points.Select(x => x * skala).ToList();
        }
    }
    public class Dzielenie : Token
    {
        public Dzielenie(Token? liczba1 = null, Token? liczba2 = null)
        {
            dzieci = new() { liczba1 ?? new Liczba(""), liczba2 ?? new Liczba("") };
            wartość = "/";
            typTokenu = TypTokenu.Operacja;
            Relacje();
        }
        public override string ToString() => $"({dzieci[0]}{wartość}{dzieci[1]})";
    }
    public class Liczba : Token
    {
        public Liczba(string wartość = "0", bool fokus = false)
        {
            base.wartość = wartość;
            this.fokus = fokus;
            typTokenu = TypTokenu.Liczba;
            AktualizujWymiary();
        }

        public void AktualizujWymiary()
        {
            Typeface typeface = new(new FontFamily("Arial"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
            FormattedText formattedText = new(
                wartość,
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                typeface,
                skala*5, // Font size
                Brushes.Black,
                1.0
            );
            wymiary = new(Max( 1.5 * skala,formattedText.Width), Max(4.5 * skala,formattedText.Height));
        }
    }
    public static class OperacjeNaTokenach
    {
        public static Token ParserTokenów(Token token, bool reset = false)
        {
            if (token.typTokenu == TypTokenu.Root && reset) token.Korzeń().ResetPozycji();
            for (int i = 0; i < token.dzieci.Count; i++) token.dzieci[i] = ParserTokenów(token.dzieci[i], reset);
            if (token.dzieci.Count > 0)
            {
                Point temp1, temp2;
                string typOperacji = token.GetType().Name;
                switch (typOperacji)
                {
                    case "Dzielenie":
                        (temp1, temp2) = token.PrzesunięcieDzielenia();
                        break;
                    case "Dodawanie":
                    case "Odejmowanie":
                    case "Mnożenie":
                        (temp1, temp2) = token.PrzesunięcieMnożenia();
                        break;
                    case "Potęgowanie":
                        (temp1, temp2) = token.PrzesunięciePotęgowania();
                        break;
                    case "Funkcja":
                    case "Nawiasy":
                    default:
                        temp1 = new(0, 0);
                        temp2 = new(0, 0);
                        break;
                };
                token.dzieci[0].PrzesuńPozycję(temp1);
                if (token.wartość != "root")
                {
                    try
                    {
                        token.dzieci[1].PrzesuńPozycję(temp2);
                    }
                    catch
                    {
                        Debug.WriteLine($"Element {token} nie posiada dwójki dzieci");
                    }
                }

                token.PrzesuńPozycję(-(temp1 + temp2));
            }
            return token;
        }
    }
}