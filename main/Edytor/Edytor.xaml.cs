using System;
using System.Windows;
using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Controls;

using obiekty;
using edytorRównań;
using System.Windows.Input;
using Point = obiekty.Point;
using System.ComponentModel;
using System.Windows.Data;

using System.Linq;
using TerraFX.Interop.Windows;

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
        readonly Random rnd = new(10);
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            token = OperacjeNaTokenach.ParserTokenów(token);
            RysowanieTokenów(token);
        }
        private void RysowanieTokenów(Token token)
        {
            Point wymEdt = new(PrzestrzeńEdytora.ActualWidth, PrzestrzeńEdytora.ActualHeight);
            foreach (Token dziecko in token.dzieci) RysowanieTokenów(dziecko);
            {
                Color randomColor = Color.FromArgb(127, (byte)rnd.Next(256), (byte)rnd.Next(256), (byte)rnd.Next(256));
                if (token.GetType().Name == "Liczba")//rysowanie znaku
                {
                    Point wym = Conv.PositionMap(token.pozycja - token.wymiary / 2, new Range<Point>(-wymEdt / 2, wymEdt / 2), new Range<Point>(new(0, 0), wymEdt));
                    TextBox tekst = new()
                    {
                        Text = token.wartość,
                        FontSize = 30,
                        Width = token.wymiary.x,
                        Height = token.wymiary.y,
                        DataContext = token
                    };
                    tekst.KeyUp += InputKeyUp;
                    Canvas.SetLeft(tekst, wym.x);
                    Canvas.SetBottom(tekst, wym.y);
                    PrzestrzeńEdytora.Children.Add(tekst);
                    if (token.fokus == true)
                    {
                        Keyboard.Focus(tekst);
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
                        Stroke = new SolidColorBrush(randomColor),
                        Fill = new SolidColorBrush(randomColor),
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
                    if (token.rodzic is not null)
                    {
                        token.rodzic.dzieci[token.adres] = coZnaleziono switch
                        {
                            '+' => new Dodawanie(new Liczba(lewyToken), new Liczba(prawyToken, true)),
                            '-' => new Odejmowanie(new Liczba(lewyToken), new Liczba(prawyToken, true)),
                            '*' => new Mnożenie(new Liczba(lewyToken), new Liczba(prawyToken, true)),
                            '/' => new Dzielenie(new Liczba(lewyToken), new Liczba(prawyToken, true)),
                            '^' => new Potęgowanie(new Liczba(lewyToken), new Liczba(prawyToken, true)),
                            _ => new Liczba("null")
                        };
                    }
                }
                else if (token.wartość == "" && e.Key.ToString() == "Back")
                {
                  if (token.rodzic is not null && token.rodzic.wartość != "root")
                    {
                        token.rodzic = new Liczba("1",true);
                    }
                    token.wartość = tekst;
                    token.fokus = true;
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
            Debug.WriteLine(this.token.ToString());
            ((MainWindow)Application.Current.MainWindow).równanie = this.token.ToString();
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

    }
}