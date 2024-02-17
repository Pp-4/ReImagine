using ReImagine.FunkcjePomocnicze;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static System.Math;

namespace ReImagine
{
    public partial class MainWindow
    {
        internal void Inincjalizacja(Stan Ustawienia)
        {
            ResXYNumber.Text = Ustawienia.SkalaRysowania.ToString();
            DepthNumber.Text = Ustawienia.MaksIteracji.ToString();
            JuliaMode.IsChecked = Ustawienia.JuliaMode;
            TempRes.IsChecked = Ustawienia.TempResolution;
            foreach (var item in Ustawienia.ListaWzorów) SelectPredefined.Items.Add(item.nazwa);
            SelectPredefined.SelectedIndex = Ustawienia.WybranyWzór;
        }
        /// <summary>
        /// wypisuje wiadomości w oknie debugowania
        /// </summary>
        /// <param name="pozycja">określa kolejność wiadomości</param>
        /// <param name="tekst">wiadomość do wypisania</param>
        /// <param name="updateNow">określa czy TextBox ma zostać od razu nadpisany</param>
        public void UpdateTextBox(int pozycja, string tekst, bool updateNow = true)
        {
            Ustawienia.Informacje[pozycja] = tekst;
            if (updateNow)
            {
                string output = "";
                foreach (string info in Ustawienia.Informacje) if (info is not null) output += info + "\n";
                if (InfoBox != null) InfoBox.Text = output;
            }
        }
        public void UpdadeEquation(string wzór)
        {
            int indeks = Ustawienia.ListaWzorów.FindLastIndex(x => x.nazwa == "własny");
            Ustawienia.ListaWzorów[indeks] = new("własny", wzór);
            Ustawienia.WybranyWzór = indeks;
            UpdateCanvas();
        }
        public void AdtVarTextChanged(object sender, RoutedEventArgs e)//aktualizacja po zmianie zawartości 
        {
            if (mainW.IsLoaded && e.Source is TextBox element)
            {
                bool temp = double.TryParse(element.Text.Replace('.', ','), out double ret);
                if (temp)
                {
                    bool re = element.Name[1..^0] == "Re";
                    AktualizujWartość(element.Name[0].ToString(), re, ret);
                    UpdateCanvas(roz);
                }
            }
        }
        public void AdtVarMouseWheel(object sender, MouseWheelEventArgs e)//wykrywa scrolling nad elementami ui
        {
            if (mainW.IsLoaded && e.Source is TextBox element)
            {
                bool temp = double.TryParse(element.Text.Replace('.', ','), out double ret);
                if (temp)
                {
                    element.Text = Round(ret + (e.Delta > 0 ? 0.1 : -0.1), 4).ToString();
                }
            }
        }
        public void AktualizujWartość(string nazwaZmiennej, bool typZmiennej, double wartość)
        {
            if (Ustawienia.Zmienne.ContainsKey(nazwaZmiennej))
                Ustawienia.Zmienne[nazwaZmiennej] = typZmiennej ?
                     new(wartość, Ustawienia.Zmienne[nazwaZmiennej].Im) :
                     new(Ustawienia.Zmienne[nazwaZmiennej].Re, wartość);
            else Ustawienia.Zmienne.Add(nazwaZmiennej, typZmiennej ? new(wartość, 1) : new(1, wartość));
        }
        public StackPanel PoleTekstowe(string nazwaZmiennej)
        {
            if (!Ustawienia.Zmienne.TryGetValue(nazwaZmiennej, out var liczba)) liczba = new(1, 1);
            TextBox Re = new()
            {
                Text = liczba.Re.ToString(),
                Width = 30,
                Name = nazwaZmiennej + "Re",
                Cursor = Cursors.SizeNS
            };
            Re.TextChanged += AdtVarTextChanged;
            Re.PreviewMouseWheel += AdtVarMouseWheel;
            TextBox Im = new()
            {
                Text = liczba.Im.ToString(),
                Width = 30,
                Name = nazwaZmiennej + "Im",
                Cursor = Cursors.SizeNS
            };
            Im.TextChanged += AdtVarTextChanged;
            Im.PreviewMouseWheel += AdtVarMouseWheel;
            Label tytuł = new() { Content = nazwaZmiennej };
            Label etykietaRe = new() { Content = "Re" };
            Label etykietaIm = new() { Content = "Im" };
            StackPanel panel = new() { Orientation = Orientation.Horizontal };
            panel.Children.Add(tytuł);
            panel.Children.Add(etykietaRe);
            panel.Children.Add(Re);
            panel.Children.Add(etykietaIm);
            panel.Children.Add(Im);
            return panel;
        }
    }
}