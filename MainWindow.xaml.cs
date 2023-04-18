using System;
using System.Timers;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static System.Math;
using System.Data;
using System.Windows.Media.Media3D;

namespace ReImagine
{
    public class LastHope
    {
        public static Point PozFizycznaMyszki = new(0, 0), PozLogicznaMyszki = new(0, 0);
        public static ComplexNumber C = new(0.3305, -0.041);
        public static Range<Point> RozmiarFizyczny = new(new(0, 0), new(100, 100));//wymiary okna fizycznego w px
        public static Range<Point> RozmiarLogiczny = new(new(-2, -2), new(2, 2));//wymiary okna logicznego , domyślnie od -2re,-2im do 2re,2im
        public static int MaksIteracji = 10;
        public static double PorcentowaSkalaRysowania = 100;//skala mniejsza niż 1 spowoduje zmniejszenie rozdzielczości renderu
        public static bool JuliaMode = true;
        public static int WybranyWzór = 0;
    }
    
    public partial class MainWindow : Window//code behind dla okna
    {
        public MainWindow() => InitializeComponent();//inicjalizacja okna
        public SetCalculations OstatniFraktal;
        


        public Point GetCanvasSize()
        {
            Point temp;
            try
            {
                if (DrawWindow is not null) temp = new(DrawWindow.ActualWidth, DrawWindow.ActualHeight);
                else temp = new(0, 0);
            }
            catch (Exception ex)
            {
                InfoBox.Text = $"{ex.Message}\n";
                temp = new(0, 0);
            }
            return temp;
        } //return current size of canvas

        public bool UpdateCanvas(double procentowaSkalaTymczasowa = 100)//aktualizacja obrazu
        {
            try
            {
                var tempSize = GetCanvasSize();
                double tempRes = Min(LastHope.PorcentowaSkalaRysowania, procentowaSkalaTymczasowa) / 100d;
                LastHope.RozmiarFizyczny.max = tempSize;
                Point FormatObrazu = Conv.Ratio(LastHope.RozmiarFizyczny.min - LastHope.RozmiarFizyczny.max);
                OstatniFraktal = new(
                    (int)(tempSize.x * tempRes),
                    (int)(tempSize.y * tempRes),
                    LastHope.C,
                    LastHope.RozmiarLogiczny.min*FormatObrazu,
                    LastHope.RozmiarLogiczny.max*FormatObrazu);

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
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {   //ustalenie zawartości okna po jego zbudowaniux
            ResXYNumber.Text = LastHope.PorcentowaSkalaRysowania.ToString();
            DepthNumber.Text = LastHope.MaksIteracji.ToString();
            LastHope.RozmiarFizyczny = new(new(0, 0), GetCanvasSize());//ustalenie wymiarów obiektu do rysowania
            foreach (var item in SetsExamples.ListaRównań) { SelectPredefined.Items.Add(item.Nazwa); }
            SelectPredefined.SelectedIndex = 0;
            UpdateCanvas();
        }

        private void DrawWindow_MouseWheel(object sender, MouseWheelEventArgs e)
        {//przybliżanie/oddalanie przy użyciu kółka myszy

            double scale = e.Delta > 0 ? 2 : 0.5;
            Point tempMin = LastHope.RozmiarLogiczny.min;
            Point tempMax = LastHope.RozmiarLogiczny.max;
            Point mousePos = LastHope.PozLogicznaMyszki;

            tempMin -= mousePos;
            tempMax -= mousePos;

            tempMin /= scale;
            tempMax /= scale;

            tempMin += mousePos;
            tempMax += mousePos;

            LastHope.RozmiarLogiczny.min = tempMin;
            LastHope.RozmiarLogiczny.max = tempMax;

            UpdateCanvas();
        }

        private void DrawWindow_MouseMove(object sender, MouseEventArgs e) //do stuff while mouse moves over canvas
        {
            LastHope.PozFizycznaMyszki = (Point)Mouse.GetPosition(DrawWindow); //pozycja myszki względem obiektu rysującego
            LastHope.PozLogicznaMyszki = Conv.PositionMap(
                LastHope.PozFizycznaMyszki,
                LastHope.RozmiarFizyczny.min,
                LastHope.RozmiarFizyczny.max,
                LastHope.RozmiarLogiczny.min,
                LastHope.RozmiarLogiczny.max);//zamiana pozycji myszki z systemu fizycznego na logiczny

            tbMouse_X.Text = LastHope.PozLogicznaMyszki.x.ToString();//uptade current position of mouse on the screen
            tbMouse_Y.Text = (LastHope.PozLogicznaMyszki.y * -1).ToString();

            InfoBox.Text = $"Pozycja x na canvas:{LastHope.PozFizycznaMyszki.x}\nPozycja y na canvas:{LastHope.PozFizycznaMyszki.y}\n";
            if (e.RightButton == MouseButtonState.Pressed)
            {
                LastHope.C = new(LastHope.PozLogicznaMyszki);//odtworzenie punktu C z obecnej pozycji logicznej myszki
                UpdateCanvas(25);
            }
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                //przesunięcie obrazu przez mysz
                //jak to zrobić jeszce nwm
                
                UpdateCanvas(25);
            }
        }
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)//aktualizacja po zmianie zawartości
        {
            if (mainW.IsLoaded &
                int.TryParse(DepthNumber.Text, out LastHope.MaksIteracji) &&
                double.TryParse(ResXYNumber.Text, out LastHope.PorcentowaSkalaRysowania))//for some reason this event fires before window initialization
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
                if (element.Name == "ResXYNumber") element.Text = Min(Max(temp + (e.Delta > 0 ? 1 : -1), 1),100).ToString(); //frontend update
                else element.Text = Max(temp + (e.Delta > 0 ? 1 : -1), 1).ToString();
            }
        }

        private void JuliaMode_Checked(object sender, RoutedEventArgs e)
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
            LastHope.RozmiarLogiczny = new(new(-2, -2), new(2, 2));
            LastHope.C = new(0.3305, -0.041);
            UpdateCanvas();
        }
        private void Redraw(object? sender = null, RoutedEventArgs? e = null)//wymusza przerysowanie na żądanie użytkownika
        {
            UpdateCanvas();
        }

        private void SelectPredefined_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var temp = e.Source as ComboBox;
            if(temp is not null) LastHope.WybranyWzór = temp.SelectedIndex;
            UpdateCanvas();
        }
    }
}