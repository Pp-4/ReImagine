using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using obiekty;
using edytorRównań;
using TerraFX.Interop.Windows;
using System.Xml.Linq;
using System.Diagnostics;

namespace ReImagine
{
    /// <summary>
    /// Logika interakcji dla klasy Edytor.xaml
    /// </summary>
    public partial class EdytorRównań : Window
    {
        public EdytorRównań()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            List<DaneTokenu> daneTokenów = new();//wymiary, LDPG i id tokenów
            List<Token> tokeny = new() { new Dzielenie(new Znak("2"), new Dzielenie(new Znak("3"), new Znak("4"))) };
            PozycjonowanieTokenów(ref tokeny, ref daneTokenów);
            RysowanieTokenów(daneTokenów);
        }
        private void PozycjonowanieTokenów(ref List<Token> listaTokenów, ref List<DaneTokenu> daneTokenów,obiekty.Point? przesunięcie = null)
        {
            przesunięcie ??= new(0, 0);
            foreach (Token token in listaTokenów) {
                obiekty.Point temp = (token.przesunięcie ?? new(0, 0)) + przesunięcie;
                daneTokenów.Add(new(token.RozmiarWew(), temp, token.typTokenu));
                if (token.dzieci is not null) PozycjonowanieTokenów(ref token.dzieci, ref daneTokenów,temp);
            }
        }
        private void RysowanieTokenów(List<DaneTokenu> daneTokenów) {
            bool temp = true;
            foreach (DaneTokenu token in daneTokenów) {
                Rectangle rect = new()
                {
                    Stroke = new SolidColorBrush(temp? Colors.Black:Colors.Red),
                    Fill = new SolidColorBrush(temp ? Colors.Black : Colors.Red),
                    Width = token.wymZew.x,
                    Height = token.wymZew.y
                };
                Canvas.SetLeft(rect, token.przesunięcie.x+100);
                Canvas.SetBottom(rect, token.przesunięcie.y+100);
                PrzestrzeńEdytora.Children.Add(rect);
                Debug.WriteLine($"{token.id} wx{token.wymZew.x} wy{token.wymZew.y} px{token.przesunięcie.x} py{token.przesunięcie.y}");
                temp = !temp;
            }
        }
    }
}