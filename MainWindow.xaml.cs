using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Collections.Generic;

using static System.Math;
using System.Reflection.Metadata;
using System.Windows.Media;
using static System.Net.Mime.MediaTypeNames;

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
        public static List<string> Informacje = new(new string[100]);
        public static ComplexNumber[] DodatkoweZmienne = new ComplexNumber[] { new(0, 0), new(0, 0), new(0, 0), new(0, 0) };

    }
    public class FieldsKeys
    {
        public static Dictionary<string, double> Pola = new();
    }
    public partial class MainWindow : Window//code behind dla okna
    {
        public MainWindow() => InitializeComponent();//inicjalizacja okna
        public SetCalculations? OstatniFraktal;
        public SetExamples sets = new();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {   //ustalenie zawartości okna po jego zbudowaniu
            LastHope.RozmiarFizyczny = new(new(0, 0), GetCanvasSize());//ustalenie wymiarów obiektu do rysowania

            ResXYNumber.Text = LastHope.SkalaRysowania.ToString();
            DepthNumber.Text = LastHope.MaksIteracji.ToString();
            JuliaMode.IsChecked = LastHope.JuliaMode;
            TempRes.IsChecked = true;
            SelectPredefined.SelectedIndex = 0;
            //SetsExamples.ListaRównań[LastHope.WybranyWzór].Interface(FunctionAddArgumentsField);

            sets.DodajMetodę("Burning Ship", (ComplexNumber[] n) => n[0].Absolute() * n[0].Absolute() + n[1]).UstawWzór("   ").UstawOpis("Płonący statek");
            sets.DodajMetodę("Multibrot", (ComplexNumber[] n) => n[0].Power(n[2].Re) + n[1]).UstawWzór("Z^N+C").DodajZmienną(new(2, 2)).UstawOpis("Zgeneralizowana wersja zbioru Mandelbrota");
            sets.DodajMetodę("Phoenix", (ComplexNumber[] n) => n[0] * n[0] + n[1] + n[2] * n[2]).UstawWzór("Z*Z+C+K*Z").DodajZmienną(new(1, 1)).UstawOpis("paulbourke.net/fractals/phoenix_julia/");
            sets.DodajMetodę("Tricorn", (ComplexNumber[] n) => (n[0] * n[0] + n[1]).Sprzężenie()).UstawWzór("~(Z*Z+C)").UstawOpis("insiders.intel.com/projects/fractal-tricorn-mandel-brot");
            sets.DodajMetodę("Test", (ComplexNumber[] n) => new(0,1)).UstawWzór("~(Z*Z/2+C)").UstawOpis("test");
            foreach (string item in sets.ListaWzorów()) { SelectPredefined.Items.Add(item); }
            sets.Aktywuj("Mandelbrot");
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
                string set = sets.AktywnaMetoda;
                sets.Aktywuj("Test");
                sets.UstawWzór(CustomEq.Text);
                sets.Aktywuj(set);
            }
            catch { return false; }
            return true;
        }
        private void DrawWindow_MouseWheel(object sender, MouseWheelEventArgs e)
        {//przybliżanie i oddalanie przy użyciu kółka myszy
            double scale = e.Delta > 0 ? 1.25 : 0.8;
            LastHope.Kamera = AffineTransformations.Zoom(scale, LastHope.Kamera, LastHope.PozLogMyszki[0]);
            UpdateCanvas(25);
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
            var element = e.Source as TextBox;
            if (mainW.IsLoaded && element is not null &&
                int.TryParse(DepthNumber.Text, out LastHope.MaksIteracji) &&
                double.TryParse(ResXYNumber.Text, out LastHope.SkalaRysowania))//for some reason this event fires before window initialization
            {
                bool temp = double.TryParse(element.Text.Replace('.', ','), out double ret);
                if (FieldsKeys.Pola.ContainsKey(element.Name)) FieldsKeys.Pola[element.Name] = temp ? ret : 0;
                else FieldsKeys.Pola.Add(element.Name, temp ? ret : 0);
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

            if (temp is not null)
            {
                LastHope.WybranyWzór = temp.SelectedIndex;
                sets.Aktywuj(sets.ListaWzorów()[temp.SelectedIndex]);
                AdtVars.Children.Clear();
                UpdateTextBox(23, $"Ilość nadmiarowych zmiennych:\n{sets.DodatkoweZmienne()}");
                if (sets.DodatkoweZmienne() > 0) Interface(AdtVars, "P");

            }
            UpdateCanvas(25);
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
                if (InfoBox != null) InfoBox.Text = output;

            }
        }
        public static StackPanel Interface(StackPanel content, string name)
        {
            TextBox P = new()
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            };
            Thickness margin = P.Margin;
            margin.Left = 10; margin.Right = 10; margin.Top = 10; margin.Bottom = 10;
            P.Margin = margin;
            P.TextWrapping = TextWrapping.Wrap;
            P.FontSize = 15;
            P.Background = Brushes.White;
            P.Width = 45;
            P.Height = 30;
            P.Text = "2";
            P.Name = name;
            P.Cursor = Cursors.SizeNS;
            var main = App.Current.MainWindow as MainWindow;
            if (main is not null)
            {
                P.TextChanged += main.TextBox_TextChanged;
                P.PreviewMouseWheel += main.TextBox_PreviewMouseWheel;

            }
            content.Children.Add(P);
            return content;

        }

        private void CustomEq_TextChanged(object sender, TextChangedEventArgs e)
        {
            string equation = CustomEq.Text;
            if (equation != null)
            {
                if (equation.Trim().Length < 1)
                {
                    equation = "0";
                    SetPos();
                }
                else if (equation[0] == '0' && equation.Length > 1 && equation[1] != '.')
                {
                    equation = equation[1..];
                    SetPos();
                }
                if (equation.Trim().Length>0)
                {
                    (List<string> tokeny, List<string> typy) = MathProcessing.Tokenizer(equation);
                    UpdateTextBox(21, $"tokeny:\n{string.Join(" ", tokeny)}", false);
                    UpdateTextBox(22, $"typy:\n{string.Join(" ", typy)}");
                    var tree = MathProcessing.TreeBuilder(tokeny, typy);
                    UpdateTextBox(23, $"drzewo:\n{tree}");
                    var output = MathProcessing.TreeParser(tree);
                    UpdateTextBox(23, $"wynik:\n{output}");
                }
            }
            void SetPos()
            {
                CustomEq.Text = equation;
                CustomEq.SelectionStart = equation.Length;
            }
            if(sets.AktywnaMetoda == "Test") UpdateCanvas(25);
        }
    }
}