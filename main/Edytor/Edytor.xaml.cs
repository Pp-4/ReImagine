using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

using obiekty;
using edytorRównań;
using Point = obiekty.Point;
using System.Windows.Media.Media3D;

namespace ReImagine
{
    /// <summary>
    /// Logika interakcji dla klasy Edytor.xaml
    /// </summary>
    public partial class EdytorRównań : Window
    {
        double skala = 10;
        public EdytorRównań()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            List<DaneTokenu> daneTokenów = new();
            Point temp1, temp2;
            Token token = new Dzielenie(new Mnożenie(new Liczba("2"), new Liczba("10")), new Dzielenie(new Liczba("5"), new Liczba("3")));


            temp1 = -PrzesunięcieMnożenia(token.dzieci[0].dzieci[0].wymiary, token.dzieci[0].wymiary);
            temp2 = PrzesunięcieMnożenia(token.dzieci[0].dzieci[1].wymiary, token.dzieci[0].wymiary);

            token.dzieci[0].dzieci[0].PrzesuńPozycję(temp1);
            token.dzieci[0].dzieci[1].PrzesuńPozycję(temp2);
            token.dzieci[0].PrzesuńPozycję(-(temp1 + temp2));

            temp1 = token.dzieci[1].dzieci[0].WymiaryŁączne();
            temp2 = token.dzieci[1].dzieci[1].WymiaryŁączne();
            temp1 = token.dzieci[1].dzieci[0].wymiary;
            temp2 = token.dzieci[1].dzieci[1].wymiary;


            token.dzieci[1].wymiary = new(Math.Max(temp1.x, temp2.x) + 2 * skala, 2 * skala);


            token.dzieci[1].wymiary = new(Math.Max(token.dzieci[1].dzieci[1].wymiary.x, token.dzieci[1].dzieci[0].wymiary.x) + 2 * skala, 2 * skala);
            temp1 = -PrzesunięcieDzielenia(token.dzieci[1].dzieci[0].wymiary, token.dzieci[1].wymiary);
            temp2 = PrzesunięcieDzielenia(token.dzieci[1].dzieci[1].wymiary, token.dzieci[1].wymiary);

            token.dzieci[1].dzieci[0].PrzesuńPozycję(temp1);
            token.dzieci[1].dzieci[1].PrzesuńPozycję(temp2);
            token.dzieci[1].PrzesuńPozycję(-(temp1 + temp2));



            temp1 = token.dzieci[0].WymiaryŁączne();
            temp2 = token.dzieci[1].WymiaryŁączne();

            token.wymiary = new(Math.Max(temp1.x, temp2.x) + 2 * skala, 2 * skala);
            temp1 = PrzesunięcieDzielenia(temp1, token.dzieci[0].wymiary);
            temp2 = -PrzesunięcieDzielenia(temp2, token.dzieci[1].wymiary);

            token.dzieci[0].PrzesuńPozycję(temp1);
            token.dzieci[1].PrzesuńPozycję(temp2,true);
            token.PrzesuńPozycję(-(temp1 + temp2));

            ListaTokenów(token, ref daneTokenów);

            RysowanieTokenów(daneTokenów);
        }
        private void ListaTokenów(Token token,ref List<DaneTokenu> lista) {
            lista.Add(new(token.wymiary,token.pozycja,token.wartość.ToString()));
            if (token.dzieci is not null) { 
                foreach(Token dziecko in token.dzieci) ListaTokenów(dziecko,ref lista);    
            }
        }
        private Point PrzesunięcieMnożenia(Point liczba, Point mnożenie) => new((Math.Abs(liczba.x) + Math.Abs(mnożenie.x)) / 2 + (1 * skala), 0);
        private Point PrzesunięcieDzielenia(Point liczba, Point dzielenie) => new(0, (Math.Abs(liczba.y) + Math.Abs(dzielenie.y)) / 2 + (1 * skala));
        private void RysowanieTokenów(List<DaneTokenu> daneTokenów)
        {
            Random rnd = new(4);
            foreach (DaneTokenu token in daneTokenów)
            {
                Point wymEdt = new(PrzestrzeńEdytora.ActualWidth, PrzestrzeńEdytora.ActualHeight);
                Point wym = Conv.PositionMap(token.pozycja - token.wymiary / 2, new Range<Point>(-wymEdt / 2, wymEdt / 2), new Range<Point>(new(0, 0), wymEdt));
                Color randomColor = Color.FromArgb(127, (byte)rnd.Next(256), (byte)rnd.Next(256), (byte)rnd.Next(256));
                Rectangle rect = new()
                {
                    Stroke = new SolidColorBrush(randomColor),
                    Fill = new SolidColorBrush(randomColor),
                    Width = token.wymiary.x,
                    Height = token.wymiary.y
                };
                TextBlock tekst = new()
                {
                    Text = token.id,
                    FontSize = 30
                };
                Canvas.SetLeft(rect, wym.x);
                Canvas.SetBottom(rect, wym.y);
                PrzestrzeńEdytora.Children.Add(rect);
                Canvas.SetLeft(tekst, wym.x);
                Canvas.SetBottom(tekst, wym.y);
                PrzestrzeńEdytora.Children.Add(tekst);
                Debug.WriteLine($"{token.id} wx{token.wymiary.x} wy{token.wymiary.y} px{token.pozycja.x} py{token.pozycja.y}");
            }
        }
    }
}