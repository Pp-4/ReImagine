using System;
using System.Windows;
using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Controls;

using ReImagine.Obiekty;
using System.Windows.Input;
using Point = ReImagine.Obiekty.Point;
using System.Linq;

namespace ReImagine
{
    /// <summary>
    /// Logika interakcji dla klasy Edytor.xaml
    /// </summary>
    ///
    public partial class EdytorRównań : Window
    {
        public EdytorRównań() => InitializeComponent();
        //Token token = new Root(new Mnożenie(new Dzielenie(new Dodawanie(), new Odejmowanie()), new Potęgowanie()));
        Token token = new Root();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //token.ZnajdźPoTokenie("0000").wartość = "5";
            //token.ZnajdźPoTokenie("00001").wartość = "2";
            token = OperacjeNaTokenach.ParserTokenów(token);
            token.UstawAdresy();
            PrzestrzeńEdytora.Children.Clear();
            this.token = OperacjeNaTokenach.ParserTokenów(this.token, true);
            RysowanieTokenów(token);
            Debug.WriteLine(token);
        }
        private void RysowanieTokenów(Token token)
        {
            Point wymEdt = new(PrzestrzeńEdytora.ActualWidth, PrzestrzeńEdytora.ActualHeight);
            foreach (Token dziecko in token.dzieci) RysowanieTokenów(dziecko);
            {
                //Color randomColor = Color.FromArgb(127, (byte)rnd.Next(256), (byte)rnd.Next(256), (byte)rnd.Next(256));
                if (token.GetType().Name == "Liczba")//rysowanie znaku
                {
                    Point wym = Conv.PositionMap(token.pozycja - token.wymiary / 2, new Range<Point>(-wymEdt / 2, wymEdt / 2), new Range<Point>(new(0, 0), wymEdt));
                    TextBox tekst = new()
                    {
                        Text = token.wartość,
                        FontSize = Token.skala*5,
                        Width = token.wymiary.x,
                        Height = token.wymiary.y,
                        DataContext = token,
                        BorderThickness = new Thickness(0),
                        Background = new SolidColorBrush(Colors.LightGray)
                    };
                    tekst.KeyUp += InputKeyUp;
                    tekst.SelectionChanged += InputClick;
                    Canvas.SetLeft(tekst, wym.x);
                    Canvas.SetBottom(tekst, wym.y);
                    PrzestrzeńEdytora.Children.Add(tekst);
                    if (token.fokus == true)
                    {
                        Keyboard.Focus(tekst);
                        if (token.karetka != -1) {
                            tekst.CaretIndex = token.karetka;
                            //token.karetka = -1;
                        }
                        else
                            tekst.CaretIndex = tekst.Text.Length;
                    }
                }
                else//rysowanie operatora
                {
                    Point wym = Conv.PositionMap(token.pozycja - token.wymiary / 2, new Range<Point>(-wymEdt / 2, wymEdt / 2), new Range<Point>(new(0, 0), wymEdt));
                    var kształtOperatora = new PointCollection();
                    foreach (Point poz in token.kształt) kształtOperatora.Add(new(poz.x, poz.y));
                    Polygon poly = new()
                    {
                        Stroke = new SolidColorBrush(Colors.DarkGray),
                        Fill = new SolidColorBrush(Colors.Black),
                        Width = token.wymiary.x,
                        Height = token.wymiary.y,
                        Points = kształtOperatora,
                        IsEnabled = false
                    };
                    Canvas.SetLeft(poly, wym.x);
                    Canvas.SetBottom(poly, wym.y);
                    PrzestrzeńEdytora.Children.Add(poly);
                }
                Debug.WriteLine($"{token.wartość} wx{token.wymiary.x} wy{token.wymiary.y} px{token.pozycja.x} py{token.pozycja.y}");
            }
        }
        private void InputClick(object sender, RoutedEventArgs e)
        {
            TextBox? element = sender as TextBox;

            Liczba? token = new();
            if (element is not null)
            {
                token = element.DataContext as Liczba;
            }
            if (token is not null && element is not null)
            {
                this.token.WyłFokus();
                token.fokus = true;
                token.karetka = element.CaretIndex;
            }
        }
        private void InputKeyUp(object sender, KeyEventArgs e)
        {
            TextBox? element = sender as TextBox;
            this.token.WyłFokus();
            Liczba? token = new();
            string tekst = "";
            if (element is not null)
            {
                token = element.DataContext as Liczba;
                tekst = element.Text;
            }
            if (token is not null)
            {
                (bool czyZnaleziono, char coZnaleziono, int gdzieZnaleziono) = RodzajOperacji(tekst);
                if (czyZnaleziono)
                {
                    (string lewyToken, string prawyToken) = PodziałTekstu(tekst, gdzieZnaleziono);
                    Token temp = coZnaleziono switch
                    {
                        '+' => new Dodawanie(new Liczba(lewyToken), new Liczba(prawyToken, true)),
                        '-' => new Odejmowanie(new Liczba(lewyToken), new Liczba(prawyToken, true)),
                        '*' => new Mnożenie(new Liczba(lewyToken), new Liczba(prawyToken, true)),
                        '/' => new Dzielenie(new Liczba(lewyToken), new Liczba(prawyToken, true)),
                        '^' => new Potęgowanie(new Liczba(lewyToken), new Liczba(prawyToken, true)),
                        _ => new Liczba("null")
                    };
                    string adres = token.adres[..^1];
                    int adr = token.adres[^1..][0] - '0';
                    this.token.ZnajdźPoTokenie(adres).dzieci[adr] = temp;
                    this.token.UstawAdresy();
                }
                else if (token.wartość == "" && e.Key.ToString() == "Back")
                {
                    string adres = token.adres[..^2];
                    int adr = token.adres[^2..][0] - '0';
                    int chdaddr = token.adres[^1..][0] - '0';
                    string alt;
                    if (this.token.ZnajdźPoTokenie(token.adres[..^1]).dzieci.Count > 1)
                    {
                        if (this.token.ZnajdźPoTokenie(token.adres[..^1]).dzieci[1 - chdaddr].dzieci.Count > 1)
                        {
                            this.token.ZnajdźPoTokenie(adres).dzieci[adr] = this.token.ZnajdźPoTokenie(token.adres[..^1]).dzieci[1 - chdaddr];
                            this.token.ZnajdźPoTokenie(adres).dzieci[adr].fokus = true;
                            Token? liczba = this.token.ZnajdźPoTokenie(adres).dzieci[adr].NajbliższaLiczba();
                            if (liczba is not null) liczba.fokus = true;
                        }
                        else
                        {
                            alt = this.token.ZnajdźPoTokenie(token.adres[..^1]).dzieci[1 - chdaddr].wartość;
                            this.token.ZnajdźPoTokenie(adres).dzieci[adr] = new Liczba(alt, true);
                        }
                    }
                    else
                    {
                        alt = "";
                        this.token.ZnajdźPoTokenie(adres).dzieci[adr] = new Liczba(alt, true);
                    }
                    this.token.UstawAdresy();
                }
                else
                {
                    token.fokus = true;
                    token.wartość = tekst;
                    token.AktualizujWymiary();
                }
            }
            PrzestrzeńEdytora.Children.Clear();
            this.token = OperacjeNaTokenach.ParserTokenów(this.token, true);
            RysowanieTokenów(this.token);
            ((MainWindow)Application.Current.MainWindow).równanie = this.token.ToString();
        }
        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            PrzestrzeńEdytora.Children.Clear();
            this.token = OperacjeNaTokenach.ParserTokenów(this.token, true);
            RysowanieTokenów(this.token);
        }

        private static (bool czyZnaleziono, char coZnaleziono, int gdzieZnaleziono) RodzajOperacji(string równanie)
        {
            string operacje = "^*/+-";
            foreach (char znak in operacje)
            {
                if (równanie.Contains(znak)) return (true, znak, równanie.IndexOf(znak));
            }
            return (false, '0', -1);
        }
        private static (string przed, string po) PodziałTekstu(string tekst, int miejscePrzerwy)
        {
            if (miejscePrzerwy < 0 || miejscePrzerwy > tekst.Length) throw new Exception("Nieprawidłowe misjce przerwania tekstu!");
            string przed = tekst[..miejscePrzerwy];
            string po = tekst[(miejscePrzerwy + 1)..];
            return (przed, po);
        }

        private void Przycisk_Abs(object sender, RoutedEventArgs e)
        {
            if (this.token.ZnajdźPoFokusie() is Liczba temp)
            {
                if (temp.karetka == -1)
                {
                    temp.wartość = $"abs({temp.wartość})";
                    temp.karetka = temp.wartość.Length - 1;
                }
                else
                {
                    temp.wartość = $"{temp.wartość[..temp.karetka]}abs(){temp.wartość[temp.karetka..]}";
                    temp.karetka += 4;
                }
                temp.AktualizujWymiary();
                PrzestrzeńEdytora.Children.Clear();
                this.token = OperacjeNaTokenach.ParserTokenów(this.token, true);
                RysowanieTokenów(this.token);
            }
        }

        private void Przycisk_Pow(object sender, RoutedEventArgs e)
        {
            if (this.token.ZnajdźPoFokusie() is Liczba temp)
            {
                if (temp.karetka == -1)
                {
                    temp.wartość = $"pow({temp.wartość},)";
                    temp.karetka = temp.wartość.Length - 1;
                }
                else
                {
                    temp.wartość = $"{temp.wartość[..temp.karetka]}pow(,){temp.wartość[temp.karetka..]}";
                    temp.karetka += 5;
                }
                temp.AktualizujWymiary();
                PrzestrzeńEdytora.Children.Clear();
                this.token = OperacjeNaTokenach.ParserTokenów(this.token, true);
                RysowanieTokenów(this.token);
            }
        }

        private void Przycisk_Moduł(object sender, RoutedEventArgs e)
        {
            if (this.token.ZnajdźPoFokusie() is Liczba temp)
            {
                if (temp.karetka == -1)
                {
                    temp.wartość = $"modul({temp.wartość})";
                    temp.karetka = temp.wartość.Length - 1;
                }
                else
                {
                    temp.wartość = $"{temp.wartość[..temp.karetka]}modul(){temp.wartość[temp.karetka..]}";
                    temp.karetka += 6;
                }
                temp.AktualizujWymiary();
                PrzestrzeńEdytora.Children.Clear();
                this.token = OperacjeNaTokenach.ParserTokenów(this.token, true);
                RysowanieTokenów(this.token);
            }
        }

        private void Przycisk_Argument(object sender, RoutedEventArgs e)
        {
            if (this.token.ZnajdźPoFokusie() is Liczba temp)
            {
                if (temp.karetka == -1)
                {
                    temp.wartość = $"arg({temp.wartość})";
                    temp.karetka = temp.wartość.Length - 1;
                }
                else
                {
                    temp.wartość = $"{temp.wartość[..temp.karetka]}arg(){temp.wartość[temp.karetka..]}";
                    temp.karetka += 4;
                }
                temp.AktualizujWymiary();
                PrzestrzeńEdytora.Children.Clear();
                this.token = OperacjeNaTokenach.ParserTokenów(this.token, true);
                RysowanieTokenów(this.token);
            }
        }

        private void Przycisk_Sprzężenie(object sender, RoutedEventArgs e)
        {
            if (this.token.ZnajdźPoFokusie() is Liczba temp)
            {
                if (temp.karetka == -1)
                {
                    temp.wartość = $"spr({temp.wartość})";
                    temp.karetka = temp.wartość.Length - 1;
                }
                else
                {
                    temp.wartość = $"{temp.wartość[..temp.karetka]}spr(){temp.wartość[temp.karetka..]}";
                    temp.karetka += 4;
                }
                temp.AktualizujWymiary();
                PrzestrzeńEdytora.Children.Clear();
                this.token = OperacjeNaTokenach.ParserTokenów(this.token, true);
                RysowanieTokenów(this.token);
            }
        }

        private void Przycisk_Real(object sender, RoutedEventArgs e)
        {
            if (this.token.ZnajdźPoFokusie() is Liczba temp)
            {
                if (temp.karetka == -1)
                {
                    temp.wartość = $"re({temp.wartość})";
                    temp.karetka = temp.wartość.Length - 1;
                }
                else
                {
                    temp.wartość = $"{temp.wartość[..temp.karetka]}re(){temp.wartość[temp.karetka..]}";
                    temp.karetka += 3;
                }
                temp.AktualizujWymiary();
                PrzestrzeńEdytora.Children.Clear();
                this.token = OperacjeNaTokenach.ParserTokenów(this.token, true);
                RysowanieTokenów(this.token);
            }
        }

        private void Przycisk_Imag(object sender, RoutedEventArgs e)
        {
            if (this.token.ZnajdźPoFokusie() is Liczba temp)
            {
                if (temp.karetka == -1)
                {
                    temp.wartość = $"im({temp.wartość})";
                    temp.karetka = temp.wartość.Length - 1;
                }
                else
                {
                    temp.wartość = $"{temp.wartość[..temp.karetka]}im(){temp.wartość[temp.karetka..]}";
                    temp.karetka += 3;
                }
                temp.AktualizujWymiary();
                PrzestrzeńEdytora.Children.Clear();
                this.token = OperacjeNaTokenach.ParserTokenów(this.token, true);
                RysowanieTokenów(this.token);
            }
        }
    }
}