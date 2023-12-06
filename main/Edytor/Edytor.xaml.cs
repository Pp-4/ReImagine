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

namespace ReImagine
{
    /// <summary>
    /// Logika interakcji dla klasy Edytor.xaml
    /// </summary>
    ///
    public partial class EdytorRównań : Window
    {
        public EdytorRównań() => InitializeComponent();
        Token token = new Root(new Mnożenie(new Dzielenie(new Dodawanie(), new Odejmowanie()), new Potęgowanie()));
        readonly Random rnd = new(10);
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //Token token = new Dodawanie(new Mnożenie(new Liczba("Z"), new Liczba("Z")), new Liczba("C"));
            //token = new Dodawanie();
            //token = new Odejmowanie();
            //token = new Potęgowanie();
            //token = new Mnożenie( new Potęgowanie( new Liczba("Z"), new Potęgowanie( new Liczba("Z"), new Liczba("2") )), new Liczba("C"));
            //token = new Potęgowanie(new Dodawanie(new Liczba("Z"), new Liczba("2")), new Liczba("C"));
            //token = new Pierwastek();
            //token = new Funkcja();
            //token = new Nawiasy();
            //token = new Całka();
            token = OperacjeNaTokenach.ParserTokenów(token);
            RysowanieTokenów(token);
        }
        private void RysowanieTokenów(Token token)
        {
            Point wymEdt = new(PrzestrzeńEdytora.ActualWidth, PrzestrzeńEdytora.ActualHeight);
            foreach (Token dziecko in token.dzieci) RysowanieTokenów(dziecko);
            {
                Color randomColor = Color.FromArgb(127, (byte)rnd.Next(256), (byte)rnd.Next(256), (byte)rnd.Next(256));
                if (token.GetType().Name == "Liczba")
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
                }
                else
                {
                    Point wym = Conv.PositionMap(token.pozycja - token.wymiary / 2, new Range<Point>(-wymEdt / 2, wymEdt / 2), new Range<Point>(new(0, 0), wymEdt));
                    var temp = new PointCollection();
                    foreach (Point poz in token.kształt) temp.Add(new(poz.x, poz.y));
                    Polygon poly = new()
                    {
                        Stroke = new SolidColorBrush(randomColor),
                        Fill = new SolidColorBrush(randomColor),
                        Width = token.wymiary.x,
                        Height = token.wymiary.y,
                        Points = temp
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
            var element = sender as TextBox;
            if (element is not null)
            {
                var token = element.DataContext as Liczba;
                if (token is not null)
                {
                    if (element.Text.Length > 0)
                    {
                        switch (element.Text.Last())
                        {
                            case '+':
                                token.rodzic.dzieci[token.adres] = new Dodawanie();
                                break;
                            case '-':
                                token.rodzic.dzieci[token.adres] = new Odejmowanie();
                                break;
                            case '*':
                                token.rodzic.dzieci[token.adres] = new Mnożenie();
                                break;
                            case '/':
                                token.rodzic.dzieci[token.adres] = new Dzielenie();
                                break;
                            case '^':
                                token.rodzic.dzieci[token.adres] = new Potęgowanie();
                                break;
                        }
                    }
                    token.wartość = element.Text;
                    token.AktualizujWymiary();
                    if (token.wartość == "" && e.Key == Key.Back)
                    {
                        if (token.rodzic is not null && token.rodzic.rodzic is not null)
                        {
                            token.rodzic.rodzic.dzieci[1 - token.adres] = new Liczba(token.rodzic.dzieci[token.adres].wartość);
                        }
                        else
                        {
                            token.wartość = "0";
                        }
                    }
                }
                this.token = OperacjeNaTokenach.ParserTokenów(this.token,true);
                PrzestrzeńEdytora.Children.Clear();
                RysowanieTokenów(this.token);
                Debug.WriteLine($"rest {e.Key}");
            }
        }
    } 
}