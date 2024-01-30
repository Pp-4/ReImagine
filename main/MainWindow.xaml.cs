using ReImagine.ObliczanieKompilacją;

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using static System.Math;
using ReImagine.Obiekty;
using Point = ReImagine.Obiekty.Point;
using ReImagine.FunkcjePomocnicze;
using TerraFX.Interop.Windows;

[assembly: AssemblyVersion("1.4.0.0")]
namespace ReImagine
{

    class FieldsKeys
    {
        internal static Dictionary<string, double> Pola = new();
    }
    public partial class MainWindow : Window//code behind dla okna
    {
        public MainWindow() => InitializeComponent();//inicjalizacja okna
        internal readonly Stan Ustawienia = new();
        internal ObliczanieMetodąKompilacji? Fraktal;
        EdytorRównań? oknoEdytora;
        Kolory? oknoPalety;
        const int roz = 50;
        private void Window_Loaded(object sender, RoutedEventArgs e) //ustalenie zawartości okna po jego zbudowaniu
        {
            Assembly? punktWejścia = Assembly.GetEntryAssembly();
            if (punktWejścia is not null) this.Title += " " + punktWejścia.GetName().Version;
            //Ustawienia.JuliaMode = true;//tymczasowo
            Ustawienia.Kamera.FizMinMax = new(new(0, 0), GetCanvasSize());//ustalenie wymiarów obiektu do rysowania
            Inincjalizacja(Ustawienia);//wartości stanu są przekazane do okna
            oknoEdytora = new();
            oknoPalety = new();
        }
        /// <summary>
        /// aktualizacja obrazu na płótnie
        /// </summary>
        /// <param name="lokalnaSkalaRysowania"></param>
        /// <returns>czy udało się wykonać aktualizację</returns>
        public bool UpdateCanvas(double lokalnaSkalaRysowania = 100)
        {

            var tempSize = GetCanvasSize();
            double tempRes;
            if (TempRes is not null && TempRes.IsChecked == true) tempRes = Min(Ustawienia.SkalaRysowania, lokalnaSkalaRysowania) / 100d;
            else tempRes = Ustawienia.SkalaRysowania / 100d;//ustawienie skali rysowania
            Ustawienia.Kamera.FizMinMax.Max = tempSize;
            tempSize *= tempRes;
            IntegralPoint ip = new((int)tempSize.x, (int)tempSize.y);
            Fraktal ??= new(this, Ustawienia.Kamera, ip);
            Fraktal.Rozdzielczość = ip;
            Fraktal.MaksimumIteracji = Ustawienia.MaksIteracji;
            Fraktal.Kamera = Ustawienia.Kamera;
            try
            {
                Fraktal.PrzygotujRównanie(string.Join("", Ustawienia.ListaWzorów[Ustawienia.WybranyWzór].równanie.Select(char.ToUpper)));
                var czas = System.Diagnostics.Stopwatch.StartNew();
                Fraktal.ObliczRównanie(Ustawienia.Zmienne, Ustawienia.JuliaMode);
                czas.Stop();
                Maluj();
                UpdateTextBox(0, Ustawienia.ListaWzorów[Ustawienia.WybranyWzór].równanie);
                UpdateTextBox(21, $"czas renderowania :\n{czas.ElapsedMilliseconds}ms");
            }
            catch (Exception ex)
            {
                UpdateTextBox(0, ex.Message);
                return false;
            }
            return true;
        }
        private void DrawWindow_MouseWheel(object sender, MouseWheelEventArgs e)
        {//przybliżanie i oddalanie przy użyciu kółka myszy
            double scale = e.Delta > 0 ? 1.25 : 0.8;
            Ustawienia.Kamera = new(AffineTransformations.Zoom(scale, Ustawienia.Kamera.MinMax, Ustawienia.PozLogMyszki[0]));
            UpdateCanvas(roz);
        }
        public void Maluj()
        {
            if (Fraktal is not null && Fraktal.DaneWyjściowe is not null)
                Img1.Source = Draw.DrawImage(Draw.MapaKolorówSIMD(Fraktal.DaneWyjściowe, Ustawienia.gradient));//rysowanie obrazu
        }
        private void DrawWindow_MouseMove(object sender, MouseEventArgs e) //funkcja obsługuje przesuwanie obrazu oraz punktu C w trybie Julii
        {
            bool PPM = e.RightButton == MouseButtonState.Pressed, LPM = e.LeftButton == MouseButtonState.Pressed;
            var temp = Mouse.GetPosition(DrawWindow);
            Ustawienia.PozFizMyszki = new(temp.X, temp.Y); //pozycja myszki na płótnie
            Ustawienia.PozLogMyszki[0] = Conv.PositionMap(Ustawienia.PozFizMyszki, Ustawienia.Kamera.FizMinMax, Ustawienia.Kamera.MinMax); //pozycja myszki na obrazie
            UpdateTextBox(10, $"Zmienna C:\n{Ustawienia.Zmienne["C"]}", false);
            UpdateTextBox(20, $"Pozycja Log Mysz:\n{Ustawienia.PozLogMyszki[0]}");

            if (LPM)
            {
                var tupla = AffineTransformations.Pan(Ustawienia.Kamera.MinMax, Ustawienia.PozLogMyszki);
                Ustawienia.Kamera.Pan(tupla.Item1);
                Ustawienia.PozLogMyszki = tupla.Item2;
                UpdateTextBox(23, $"acc :\n{(Fraktal is not null ? Fraktal.Akumulator : "")}");
            }

            if (PPM)
                Ustawienia.Zmienne["C"] = (ComplexNumber)Ustawienia.PozLogMyszki[0];
            if (LPM | PPM) UpdateCanvas(roz);
            Ustawienia.PozLogMyszki[1] = Ustawienia.PozLogMyszki[0];
        }
        public void TextBox_TextChanged(object sender, RoutedEventArgs e)//aktualizacja po zmianie zawartości 
        {
            var element = e.Source as TextBox;
            if (mainW.IsLoaded && element is not null &&
                int.TryParse(DepthNumber.Text, out Ustawienia.MaksIteracji) &&
                double.TryParse(ResXYNumber.Text, out Ustawienia.SkalaRysowania))//event odpala się w trakcie inicjalizacji okna
            {
                bool temp = double.TryParse(element.Text.Replace('.', ','), out double ret);
                if (FieldsKeys.Pola.ContainsKey(element.Name)) FieldsKeys.Pola[element.Name] = temp ? ret : 0;
                else FieldsKeys.Pola.Add(element.Name, temp ? ret : 0);
                UpdateCanvas(roz);
            }
        }
        public void TextBox_PreviewMouseWheel(object sender, MouseWheelEventArgs e)//wykrywa scrolling nad elementami ui
        {
            var element = e.Source as TextBox;
            if (element is not null)
            {
                int temp = Conv.StrToInt(element.Text);
                if (element.Name == "ResXYNumber") element.Text = Min(Max(temp + (e.Delta > 0 ? 1 : -1), 1), 100).ToString();
                else element.Text = Max(temp + (e.Delta > 0 ? 1 : -1), 1).ToString();
            }
        }
        private void JuliaMode_Checked(object sender, RoutedEventArgs e)//przełącza rysowanie w tryb Julii
        {
            Ustawienia.JuliaMode = sender is CheckBox temp && temp.IsChecked == true;
            UpdateCanvas();
        }
        private void DrawWindow_SizeChanged(object? sender = null, SizeChangedEventArgs? e = null)//wymusza przerysowanie przy zmianie rozmiaru okna
        {
            Ustawienia.Kamera.FizMinMax.Max = GetCanvasSize();
            Ustawienia.Kamera = new(AffineTransformations.Ratio(Ustawienia.Kamera.MinMax, Ustawienia.Kamera.FizMinMax.Min - Ustawienia.Kamera.FizMinMax.Max));
            UpdateCanvas(roz);
        }
        private void Reset(object? sender = null, RoutedEventArgs? e = null)//odtwarza domyślny zbiór po kliknięciu na przycisk
        {
            Ustawienia.Kamera = new(new(-2, -2), new(2, 2));
            Ustawienia.Zmienne["C"] = new(0.3305, -0.041);
            DrawWindow_SizeChanged();//po resecie trzeba sprawdzić rozmiar okna
        }
        private void Redraw(object? sender = null, RoutedEventArgs? e = null) => UpdateCanvas();//wymusza przerysowanie na żądanie użytkownika
        private void TempRes_Click(object sender, RoutedEventArgs e) => UpdateCanvas(roz);//zmniejsza rozdzielczość rysowania
        private void ZmianaWybranegoWzoru(object sender, SelectionChangedEventArgs e)//zmienia rysowany wzór
        {
            if (e.Source is ComboBox temp)
            {
                int indeks = Ustawienia.ListaWzorów.FindIndex(x => x.nazwa == temp.SelectedValue.ToString());
                Ustawienia.WybranyWzór = indeks;
                SelectPredefined.SelectedIndex = indeks;
                UpdateCanvas();
            }
        }
        /// <summary>
        /// Zwraca rozmiar obszaru rysującego w pikselach
        /// </summary>
        /// <returns>wymiary obszaru w px</returns>
        public Point GetCanvasSize()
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

        private void ExportClik(object sender, RoutedEventArgs e)
        {
            if (Fraktal is not null && Fraktal.DaneWyjściowe is not null)
            {
                BitmapSource obraz = Draw.DrawImage(Draw.MapaKolorówSIMD(Fraktal.DaneWyjściowe, Ustawienia.gradient));
                ImageExport.ExportPNG(obraz);
            }
        }
        private void OtwórzEdytor(object sender, RoutedEventArgs e)
        {
            if (oknoEdytora is not null)
            {
                if (!oknoEdytora.IsLoaded)
                {
                    oknoEdytora = new();
                    oknoEdytora.Show();
                }
                else oknoEdytora.Focus();
            }
        }
        private void OtwórzPaletę(object sender, RoutedEventArgs e)
        {
            if (oknoPalety is not null)
            {
                if (!oknoPalety.IsLoaded)
                {
                    oknoPalety = new();
                    oknoPalety.Show();
                }
                else oknoPalety.Focus();
            }
        }
        private void ZamknijProgram(object sender, System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosed(e);
            Application.Current.Shutdown();
        }
        public void UtwórzPola(Dictionary<string, ComplexNumber> zmienne)
        {//dodać test czy nowe zmienne wymagają zmiany
            DodatkoweZmienne.Children.Clear();
            List<string> wykluczoneZmienne = new() { "Z", "C", "I" };
            foreach (string zmienna in zmienne.Keys)
            {
                if (!wykluczoneZmienne.Contains(zmienna))
                {
                    var pole = PoleTekstowe(zmienna);
                    DodatkoweZmienne.Children.Add(pole);
                }
            }
        }
        public ComplexNumber PrzekażWartośćPola(string nazwaPola) => Ustawienia.Zmienne.ContainsKey(nazwaPola) ? Ustawienia.Zmienne[nazwaPola] : new(0, 0);
    }
}