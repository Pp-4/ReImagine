using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Collections.Generic;

using static System.Math;
using System.Reflection.Metadata;

namespace ReImagine
{
    public class LastHope
    {
        /*
         Wyjaśnienie pojęć:
            Płótno - obszar wewnątrz elementu canvas, na którym program rysuje fraktale
            Obraz - graficzny wynik obliczeń, który po konwersji zostanie narysowany na płótnie

            Pozycja fizyczna - para zmiennych x i y odnoszących się do pozycji punktu na płótnie
            Pozycja logiczna - para zmiennych Re i Im odnoszących się do pozycji punktu na obrazie

         Istnienie systemu fizycznego i logicznego wynika z konieczności
         separacji warstwy fizycznej(ekranu, okna) mierzonej w pikselach
         od warstwy logicznej(obliczeń) mierzonej liczbami zespolonymi
         */
        public static Point PozFizMyszki = new(0, 0);
        //public static List<(Point, bool)> PozLogicznaMyszki = new List<(Point, bool)> { (new(0, 0), false), (new(0, 0), false) };
        public static Point[] PozLogMyszki = new Point[2] { new(0, 0), new(0, 0) };
        public static ComplexNumber C = new(0.3305, -0.041);
        public static Range<Point> RozmiarFizyczny = new(new(0, 0), new(100, 100));//wymiary w którym odbywa się rysowanie wyrażone w px
        public static Range<Point> Kamera = new(new(-2, -2), new(2, 2));//obszar kamery , wyrażony jako para punktów : min(x,y) i max(x,y)
        public static int MaksIteracji = 20;
        public static double SkalaRysowania = 100;//skala mniejsza niż 100 spowoduje zmniejszenie rozdzielczości
        public static bool JuliaMode = false, RelativeJuliaPosition = false;
        public static int WybranyWzór = 0;
        public static List<string> Informacje = new List<string>(new string[100]);

    }
    public partial class MainWindow : Window//code behind dla okna
    {
        public MainWindow() => InitializeComponent();//inicjalizacja okna
        public SetCalculations OstatniFraktal;
        public Set sets = new();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {   //ustalenie zawartości okna po jego zbudowaniu
            LastHope.RozmiarFizyczny = new(new(0, 0), GetCanvasSize());//ustalenie wymiarów obiektu do rysowania

            ResXYNumber.Text = LastHope.SkalaRysowania.ToString();
            DepthNumber.Text = LastHope.MaksIteracji.ToString();
            JuliaMode.IsChecked = LastHope.JuliaMode;
            TempRes.IsChecked = false;
            SelectPredefined.SelectedIndex = 0;
            //SetsExamples.ListaRównań[LastHope.WybranyWzór].Interface(FunctionAddArgumentsField);

            sets.DodajMetodę("Burning Ship", (ComplexNumber[] n) => n[0].Absolute() * n[0].Absolute() + n[1]).DodajWzór("|Z|*|Z|+C").DodajOpis("Płonący statek");
            sets.DodajMetodę("Multibrot", (ComplexNumber[] n) => n[0].Power(3) + n[1]).DodajWzór("Z^N+C").DodajZmienną("P",new(2,2)).DodajOpis("Zgeneralizowana wersja zbioru Mandelbrota");
            sets.DodajMetodę("Phoenix", (ComplexNumber[] n) => n[0] * n[0] + n[1] + n[0] * n[2]).DodajWzór("Z*Z+C+K*Z").DodajZmienną("K",new(1,1)).DodajOpis("paulbourke.net/fractals/phoenix_julia/");
            sets.DodajMetodę("Tricorn", (ComplexNumber[] n) => (n[0] * n[0] + n[1]).Conjugate()).DodajWzór("~(Z*Z+C)").DodajOpis("insiders.intel.com/projects/fractal-tricorn-mandel-brot");
            foreach (string item in sets.ListaWzorów()) { SelectPredefined.Items.Add(item); }
            sets.Aktywuj("Mandelbrot");
            //sets.addSet("test");
            //sets.method("test").addVariables("p");
            //sets.method("test").addEquation("z*z+c+p*z");
            //sets.select("test");
            //sets.getEquation();
            //sets.getSetList();
        }

        public bool UpdateCanvas(double lokalnaSkalaRysowania = 100)//aktualizacja obrazu na płótnie
        {
            try
            {
                var tempSize = GetCanvasSize();
                double tempRes;
                if (TempRes is not null && TempRes.IsChecked == true) tempRes = Min(LastHope.SkalaRysowania, lokalnaSkalaRysowania) / 100d;
                else tempRes = LastHope.SkalaRysowania / 100d;//ustawienie skali rysowania
                LastHope.RozmiarFizyczny.max = tempSize;
                tempSize *= tempRes;
                OstatniFraktal = new((int)tempSize.x, (int)tempSize.y, LastHope.C, LastHope.Kamera);
                OstatniFraktal.JuliaMode = LastHope.JuliaMode;//wybranie trybu Julii
                OstatniFraktal.Iteration(LastHope.MaksIteracji);//obliczenia
                Img1.Source = Draw.DrawImage(Draw.ColorMap(OstatniFraktal.DepthMatrix));//rysowanie obrazu
            }
            catch { return false; }
            return true;
        }
        private void DrawWindow_MouseWheel(object sender, MouseWheelEventArgs e)
        {//przybliżanie i oddalanie przy użyciu kółka myszy
            double scale = e.Delta > 0 ? 1.25 : 0.8;
            LastHope.Kamera = AffineTransformations.Zoom(scale, LastHope.Kamera, LastHope.PozLogMyszki[0]);
            UpdateCanvas();
        }
        private void DrawWindow_MouseMove(object sender, MouseEventArgs e) //funkcja obsługuje przesuwanie obrazu oraz punktu C w trybie Julii
        {
            bool PPM = e.RightButton == MouseButtonState.Pressed, LPM = e.LeftButton == MouseButtonState.Pressed;

            LastHope.PozFizMyszki = (Point)Mouse.GetPosition(DrawWindow); //pozycja myszki na płótnie
            LastHope.PozLogMyszki[0] = Conv.PositionMap(LastHope.PozFizMyszki, LastHope.RozmiarFizyczny, LastHope.Kamera); //pozycja myszki na obrazie
            UpdateTextBox(10, $"Zmienna C:\n{LastHope.C}", false);
            UpdateTextBox(20, $"Pozycja Log Mysz:\n{LastHope.PozLogMyszki[0]}");
            Point delta = LastHope.PozLogMyszki[0] - LastHope.PozLogMyszki[1];
            if (LPM) (LastHope.Kamera, LastHope.PozLogMyszki) = AffineTransformations.Pan(LastHope.Kamera, LastHope.PozLogMyszki);
            if (PPM) LastHope.C += (ComplexNumber)delta;
            if (LPM | PPM) UpdateCanvas(25);
            LastHope.PozLogMyszki[1] = LastHope.PozLogMyszki[0];
        }
        public void TextBox_TextChanged(object sender, RoutedEventArgs e)//aktualizacja po zmianie zawartości
        {
            if (mainW.IsLoaded &
                int.TryParse(DepthNumber.Text, out LastHope.MaksIteracji) &&
                double.TryParse(ResXYNumber.Text, out LastHope.SkalaRysowania))//for some reason this event fires before window initialization
            {
                UpdateCanvas(25);
            }
        }
        public void TextBox_PreviewMouseWheel(object sender, MouseWheelEventArgs e)//wykrywa scrolling nad elementami ui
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
        private void DrawWindow_SizeChanged(object? sender = null, SizeChangedEventArgs? e = null)//wymusza przerysowanie przy zmianie rozmiaru okna
        {
            LastHope.RozmiarFizyczny.max = GetCanvasSize();
            LastHope.Kamera = AffineTransformations.Ratio(LastHope.Kamera, LastHope.RozmiarFizyczny.min - LastHope.RozmiarFizyczny.max);
            UpdateCanvas(25);
        }
        private void Reset(object? sender = null, RoutedEventArgs? e = null)//odtwarza domyślny zbiór po kliknięciu na przycisk
        {
            LastHope.Kamera = new(new(-2, -2), new(2, 2));
            LastHope.C = new(0.3305, -0.041);
            DrawWindow_SizeChanged();//po resecie trzeba sprawdzić rozmiar okna
        }
        private void Redraw(object? sender = null, RoutedEventArgs? e = null)//wymusza przerysowanie na żądanie użytkownika
        {
            UpdateCanvas();
        }
        private void SelectPredefined_SelectionChanged(object sender, SelectionChangedEventArgs e)//zmienia rysowany wzór
        {
            var temp = e.Source as ComboBox;
            
            if (temp is not null) {
                LastHope.WybranyWzór = temp.SelectedIndex;
                sets.Aktywuj(sets.ListaWzorów()[temp.SelectedIndex]);
            }
            
            //SetsExamples.ListaRównań[LastHope.WybranyWzór].Interface(FuntionAddArgumentsField);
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
                UpdateTextBox(0, $"{ex.Message}");
                wymiary = new(0, 0);
            }
            return wymiary;
        }
        public void UpdateTextBox(int pozycja, string tekst, bool updateNow = true)
        {
            //pozycja określa kolejność wiadomości
            //tekst zawiera wiadomość do wypisania
            //updateNow określa czy TextBox ma zostać od razu nadpisany
            LastHope.Informacje[pozycja] = tekst;
            if (updateNow)
            {
                string output = "";
                foreach (string info in LastHope.Informacje) if (info is not null) output += info + "\n";
                InfoBox.Text = output;
            }
        }
    }
}