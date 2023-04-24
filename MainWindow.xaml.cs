using System;
using System.Timers;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static System.Math;
using System.Data;
using System.Windows.Media.Media3D;
using System.Collections.Generic;

namespace ReImagine
{
    public class LastHope
    {
        public static Point PozFizycznaMyszki = new(0, 0);
        public static List<(Point, bool)> PozLogicznaMyszki = new List<(Point, bool)> { (new(0, 0), false), (new(0, 0), false) };
        //lista kolejnych pozycji logicznych myszki, zaczynając od najnowszej

        public static ComplexNumber C = new(0.3305, -0.041);
        public static Range<Point> RozmiarFizyczny = new(new(0, 0), new(100, 100));//wymiary w którym odbywa się rysowanie wyrażone w px
        public static Range<Point> Kamera = new(new(-2, -2), new(2, 2));//obszar kamery , wyrażony jako para punktów : min(x,y) i max(x,y)
        public static int MaksIteracji = 20;
        public static double SkalaRysowania = 100;//skala mniejsza niż 100 spowoduje zmniejszenie rozdzielczości
        public static bool JuliaMode = false;
        public static int WybranyWzór = 0;
        public static List<string> Informacje = new List<string> (new string[10]);
    }

    public partial class MainWindow : Window//code behind dla okna
    {
        public MainWindow() => InitializeComponent();//inicjalizacja okna
        public SetCalculations OstatniFraktal;


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {   //ustalenie zawartości okna po jego zbudowaniu
            LastHope.RozmiarFizyczny = new(new(0, 0), GetCanvasSize());//ustalenie wymiarów obiektu do rysowania

            ResXYNumber.Text = LastHope.SkalaRysowania.ToString();
            DepthNumber.Text = LastHope.MaksIteracji.ToString();
            JuliaMode.IsChecked = LastHope.JuliaMode;
            TempRes.IsChecked = false;
            foreach (var item in SetsExamples.ListaRównań) { SelectPredefined.Items.Add(item.Nazwa); }
            SelectPredefined.SelectedIndex = 0;

            UpdateCanvas();
        }

        public bool UpdateCanvas(double lokalnaSkalaRysowania = 100)//aktualizacja obrazu
        {
            try
            {
                var tempSize = GetCanvasSize();
                double tempRes;
                if (TempRes is not null && TempRes.IsChecked == true) tempRes = Min(LastHope.SkalaRysowania, lokalnaSkalaRysowania) / 100d;
                else tempRes = LastHope.SkalaRysowania / 100d;
                LastHope.RozmiarFizyczny.max = tempSize;

                Point FormatObrazu = Conv.Ratio(LastHope.RozmiarFizyczny.min - LastHope.RozmiarFizyczny.max);

                UpdateTextBox(0, $" ratio: {FormatObrazu}");
                OstatniFraktal = new(
                    (int)(tempSize.x * tempRes),
                    (int)(tempSize.y * tempRes),
                    LastHope.C,
                    LastHope.Kamera.min * FormatObrazu,
                    LastHope.Kamera.max * FormatObrazu);

                OstatniFraktal.juliaMode = LastHope.JuliaMode;
                OstatniFraktal.Iteration(LastHope.MaksIteracji);

                Img1.Source = Draw.DrawImage(Draw.ColorMap(OstatniFraktal.DepthMatrix));
            }
            catch
            {
                return false;
            }
            return true;
        }
        public void UpdateTextBox(int pozycja, string tekst, bool updateNow = true) {
            //pozycja określa kolejność wiadomości
            //tekst zawiera wiadomość do wypisania
            //updateNow określa czy TextBox ma zostać od razu nadpisany
            LastHope.Informacje[pozycja] = tekst;
            if (updateNow)
            {
                string output = "";
                foreach (string info in LastHope.Informacje) output += info + "\n";
                InfoBox.Text = output;
            }
        }
        private void DrawWindow_MouseWheel(object sender, MouseWheelEventArgs e)
        {//przybliżanie/oddalanie przy użyciu kółka myszy
            double scale = e.Delta > 0 ? 2 : 0.5;
            LastHope.Kamera = AffineTransformations.Zoom(scale, LastHope.Kamera, LastHope.PozLogicznaMyszki[0].Item1);
            UpdateCanvas();
        }

        private void DrawWindow_MouseMove(object sender, MouseEventArgs e) //do stuff while mouse moves over canvas
        {
            bool PPM = e.RightButton == MouseButtonState.Pressed;
            bool LPM = e.LeftButton == MouseButtonState.Pressed;

            LastHope.PozFizycznaMyszki = (Point)Mouse.GetPosition(DrawWindow); //pozycja myszki względem obiektu rysującego
            LastHope.PozLogicznaMyszki[1] = LastHope.PozLogicznaMyszki[0];
            LastHope.PozLogicznaMyszki[0] = (Conv.PositionMap(  LastHope.PozFizycznaMyszki,
                                                                LastHope.RozmiarFizyczny.min,
                                                                LastHope.RozmiarFizyczny.max,
                                                                LastHope.Kamera.min,
                                                                LastHope.Kamera.max),
                                                             LPM);//zamiana pozycji myszki z systemu fizycznego na logiczny
            var (poz1, press1) = LastHope.PozLogicznaMyszki[0];
            var (poz2, press2) = LastHope.PozLogicznaMyszki[1];

            UpdateTextBox(1, $"Pozycja Fizyczna:\n{LastHope.PozFizycznaMyszki}",false);
            UpdateTextBox(2, $"Pozycja Logiczna:\n{(ComplexNumber)LastHope.PozLogicznaMyszki[0].Item1}");

            Point Delta = poz1 - poz2 * (press1&press2?1:0);//Delta będzie różnicą, tylko jeżeli przy obu ruchach myszy LPM był wciśnięty

            if (PPM) LastHope.C = new(LastHope.PozLogicznaMyszki[0].Item1);//odtworzenie punktu C z obecnej pozycji logicznej myszki
            if (LPM) LastHope.Kamera = AffineTransformations.Pan(LastHope.Kamera, Delta);//przesuwanie kamery myszką
            if ((PPM && LastHope.JuliaMode) | LPM) UpdateCanvas(25);
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)//aktualizacja po zmianie zawartości
        {
            if (mainW.IsLoaded &
                int.TryParse(DepthNumber.Text, out LastHope.MaksIteracji) &&
                double.TryParse(ResXYNumber.Text, out LastHope.SkalaRysowania))//for some reason this event fires before window initialization
            {
                UpdateCanvas(25);
            }
        }

        private void TextBox_PreviewMouseWheel(object sender, MouseWheelEventArgs e)//wykrywa scrolling nad elementami ui
        {
            var element = e.Source as TextBox;
            if (element is not null)
            {
                int temp = Conv.StrToInt(element.Text);
                if (element.Name == "ResXYNumber") element.Text = Min(Max(temp + (e.Delta > 0 ? 1 : -1), 1), 100).ToString(); //frontend update
                else element.Text = Max(temp + (e.Delta > 0 ? 1 : -1), 1).ToString();
            }
        }

        private void JuliaMode_Checked(object sender, RoutedEventArgs e)//przełącza rysowanie w tryb Julii
        {
            var temp = e.Source as CheckBox;
            if (temp is not null && temp.IsChecked == true) LastHope.JuliaMode = true;
            else LastHope.JuliaMode = false;
            UpdateCanvas();
        }

        private void DrawWindow_SizeChanged(object sender, SizeChangedEventArgs e)//wymusza przerysowanie przy zmianie rozmiaru okna
        {
            UpdateCanvas(25);
        }

        private void Reset(object? sender = null, RoutedEventArgs? e = null)//odtwarza domyślny zbiór po kliknięciu na przycisk
        {
            LastHope.Kamera = new(new(-2, -2), new(2, 2));
            LastHope.C = new(0.3305, -0.041);
            UpdateCanvas();
        }
        private void Redraw(object? sender = null, RoutedEventArgs? e = null)//wymusza przerysowanie na żądanie użytkownika
        {
            UpdateCanvas();
        }

        private void SelectPredefined_SelectionChanged(object sender, SelectionChangedEventArgs e)//zmienia rysowany wzór
        {
            var temp = e.Source as ComboBox;
            if (temp is not null) LastHope.WybranyWzór = temp.SelectedIndex;
            UpdateCanvas();
        }

        private void TempRes_Click(object sender, RoutedEventArgs e)//zmniejsza rozdzielczość rysowania
        {
            UpdateCanvas(25);
        }

        public Point GetCanvasSize()//zwraca rozmiar obszaru rysującego w pikselach
        {
            Point wymiary;
            try
            {
                if (DrawWindow is not null) wymiary = new(DrawWindow.ActualWidth, DrawWindow.ActualHeight);
                else wymiary = new(0, 0);
            }
            catch (Exception ex)
            {
                UpdateTextBox(5, $"{ex.Message}");
                wymiary = new(0, 0);
            }
            return wymiary;
        } 
    }
}