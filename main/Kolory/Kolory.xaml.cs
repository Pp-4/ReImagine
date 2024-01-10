using System;
using System.Numerics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;

using static System.Math;
using obiekty;

namespace ReImagine
{
    /// <summary>
    /// Klasa odpowiedzialna za wybór gradientu używanego do kolorowania fraktali
    /// </summary>
    public partial class Kolory : Window
    {
        public Kolory() => InitializeComponent();
        private double[,]? BaseGradientBox;
        private Gradient gradient;
        private bool updatingFront = false, updatingBack = false;
        private bool oknoZaładowane = false;
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            oknoZaładowane = true;
            GetGradientFromOG();
            UpdateFrontEnd();
            Resize();
        }
        /// <summary>
        /// Koloruje GradientCanvas
        /// </summary>
        private void ColorGradientSIMD()
        {
            if (BaseGradientBox is not null) GradientCanvas.Source = Draw.DrawImage(Draw.RozszerzonaMapaKolorówSIMD(BaseGradientBox, gradient));
        }
        /// <summary>
        /// Tworzy macierz o podanych wartościach i uzupełnia wszystkie komórki numerem kolumny
        /// </summary>
        private static double[,] CreateMatrix(double width, double height)
        {
            double[,] matrix = new double[(int)width, (int)height];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = i;
                }
            }
            return matrix;
        }
        /// <summary>
        /// Sprawdza czy podany tekst jest liczbą naturalną
        /// </summary>
        /// <param name="value">wartość do sprawdzenia</param>
        /// <returns>wynik sprawdzenia</returns>
        private static bool IsNatural(string value)
        {
            if (int.TryParse(value, out int result))
            {
                return result != 0 || value.Length <= 1;
            }
            return false;
        }
        private void UpdateFrontEnd()
        {
            if (oknoZaładowane)
            {
                updatingFront = true;
                PhaseSldR.Value = (int)gradient.Faza.X;
                PhaseSldG.Value = (int)gradient.Faza.Y;
                PhaseSldB.Value = (int)gradient.Faza.Z;

                FreqSldR.Value = (int)gradient.Częstotliowść.X;
                FreqSldG.Value = (int)gradient.Częstotliowść.Y;
                FreqSldB.Value = (int)gradient.Częstotliowść.Z;

                MultiSld0.Value = (int)gradient.C;
                ShiftSld0.Value = (int)gradient.D;
                updatingFront = false;
                ColorGradientSIMD();
            }
        }
        private void UpdateBackEnd(int src)
        {
            if (oknoZaładowane && !updatingFront)
            {
                updatingBack = true;
                if (src == 1)
                {
                    _ = float.TryParse(PhaseBoxR.Text, out float R);
                    _ = float.TryParse(PhaseBoxG.Text, out float G);
                    _ = float.TryParse(PhaseBoxB.Text, out float B);
                    gradient.Faza = new(R, G, B);
                    _ = float.TryParse(FreqBoxR.Text, out R);
                    _ = float.TryParse(FreqBoxG.Text, out G);
                    _ = float.TryParse(FreqBoxB.Text, out B);
                    gradient.Częstotliowść = new(R, G, B);
                    _ = int.TryParse(MultiBox0.Text, out int C);
                    _ = int.TryParse(ShiftBox0.Text, out int D);
                    gradient.C = C;
                    gradient.D = D;
                }
                else
                {
                    gradient.Faza = new((float)PhaseSldR.Value, (float)PhaseSldG.Value, (float)PhaseSldB.Value);
                    gradient.Częstotliowść = new((float)FreqSldR.Value, (float)FreqSldG.Value, (float)FreqSldB.Value);
                    gradient.C = (int)MultiSld0.Value;
                    gradient.D = (int)ShiftSld0.Value;
                }
                updatingBack = false;
                UpdateFrontEnd();
            }
        }
        private void GetGradientFromOG() => gradient = ((MainWindow)Application.Current.MainWindow).gradient;
        /// <summary>
        /// Upewnia się, że do elementu TextBox zostanie przekazana liczba
        /// </summary>
        private void TextBoxInputPreview(object sender, TextCompositionEventArgs e)
        {
            if (sender is TextBox tb)
            {
                int ci = tb.CaretIndex;
                string tekst = ci < tb.Text.Length ? tb.Text[..ci] + e.Text + tb.Text[ci..] : tb.Text + e.Text;
                if (!IsNatural(tekst)) e.Handled = true;
            }
        }
        /// <summary>
        /// Dopasowuje wymiar podglądu do rozmiaru canvas
        /// </summary>
        private void Resize(object? sender = null, SizeChangedEventArgs? e = null)
        {
            BaseGradientBox = CreateMatrix(Max(CanvasParent.ActualWidth, GradientCanvas.ActualWidth), Max(CanvasParent.ActualHeight, GradientCanvas.ActualHeight));
            ColorGradientSIMD();
        }
        /// <summary>
        /// Ogranicza zakres możliwych wartości na 0 - 255
        /// </summary>
        private void ValueChangeDetecetd(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                _ = int.TryParse(textbox.Text, out int wynik);
                string ret = (wynik > 255) ? "255" : wynik.ToString();
                textbox.Text = ret;
                textbox.CaretIndex = ret.Length;
                UpdateBackEnd(1);
            }
            else UpdateBackEnd(2);

        }
        /// <summary>
        /// Wykrywa scrolling nad elementami TextBox
        /// </summary>
        public void MouseWheelDetected(object sender, MouseWheelEventArgs e)
        {
            if (sender is TextBox textbox && int.TryParse(textbox.Text, out int wynik))
            {
                textbox.Text = (wynik + e.Delta / 100).ToString();
                UpdateBackEnd(1);
            }
            else if (sender is Slider slider)
            {
                slider.Value += e.Delta / 100;
                UpdateBackEnd(2);
            }

        }
        /// <summary>
        /// Przekazuje gradient do głównego okna
        /// </summary>
        private void ApplyGradient_Click(object _, RoutedEventArgs __)
        {
            MainWindow og = (MainWindow)Application.Current.MainWindow;
            og.gradient = gradient;
            og.UpdateCanvas(25);
        }
    }
}