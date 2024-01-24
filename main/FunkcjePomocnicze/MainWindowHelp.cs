using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows;
using ReImagine.FunkcjePomocnicze;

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
    }
}
