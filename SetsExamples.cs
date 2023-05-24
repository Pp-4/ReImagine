using ReImagine;
using System;
using System.Windows.Controls;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Input;
using System.Windows.Media.Media3D;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls.Primitives;
using System.Reflection;
using System.Collections;
using System.Windows.Navigation;
using System.Threading;

namespace ReImagine
{
    public class ZbiórZespolony
    {
        public StackPanel Interface(StackPanel content)
        {
            content.Children.Clear();
            TextBox P = new();
            P.HorizontalAlignment = HorizontalAlignment.Left;
            P.VerticalAlignment = VerticalAlignment.Top;
            Thickness margin = P.Margin;
            margin.Left = 10; margin.Right = 10; margin.Top = 10; margin.Bottom = 10;
            P.Margin = margin;
            P.TextWrapping = TextWrapping.Wrap;
            P.FontSize = 15;
            P.Background = Brushes.White;
            P.Width = 45;
            P.Height = 30;
            P.Text = "10";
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
    public class Set
    {
        class Zbiór
        {
            public string Nazwa { get; set; }
            public string Opis { get; set; }
            public Dictionary<string,ComplexNumber> zmienne { get; set; }
            public string Wzór { get; set; }
            public Func<ComplexNumber[], ComplexNumber> Równanie { get; set; }
            public Zbiór(string nazwa, Dictionary<string, ComplexNumber> zmienne, string wzór, Func<ComplexNumber[], ComplexNumber> równanie, string opis = "")
            {
                this.Nazwa = nazwa;
                this.zmienne = zmienne;
                this.Wzór = wzór;
                this.Równanie = równanie;
                this.Opis = opis;
            }
        }
        readonly Dictionary<string, Zbiór> metody;
        string AktywnaMetoda;
        public Set()
        {
            metody = new();
            this.DodajMetodę("Mandelbrot", (ComplexNumber[] n) => n[0] * n[0] + n[1]);
            AktywnaMetoda = "Mandelbrot";
            metody[AktywnaMetoda].Opis = "Zbiór Mandelbrota";
        }
        public Set DodajMetodę(string nazwa, Func<ComplexNumber[], ComplexNumber> równanie)
        {
            metody.Add(nazwa, new(nazwa, new Dictionary<string, ComplexNumber> { { "Z", new(0, 0) },{ "C", new(0, 0) } }, "Z*Z+C", równanie));
            return this;
        }
        public Set DodajZmienną(string nazwa, ComplexNumber zmienna)
        {
            metody[AktywnaMetoda].zmienne.Add(nazwa, zmienna);
            return this;
        }
            public Set DodajWzór(string wzór)
        {
            metody[AktywnaMetoda].Wzór = wzór;
            return this;
        }
        public Set DodajRównanie(Func<ComplexNumber[], ComplexNumber> równanie)
        {
            metody[AktywnaMetoda].Równanie = równanie;
            return this;
        }
        public Set DodajOpis(string opis)
        {
            metody[AktywnaMetoda].Opis = opis;
            return this;
        }
        public Set Aktywuj(string nazwa = "")
        {
            AktywnaMetoda = nazwa;
            return this;
        }
        public ComplexNumber Równanie(params ComplexNumber[] a) => metody[AktywnaMetoda].Równanie(a);
        public List<string> ListaWzorów() => new List<string>(this.metody.Keys);
        public int DodatkoweZmienne() => metody[AktywnaMetoda].zmienne.Count - 2;
        public Dictionary<string, ComplexNumber> ListaZmiennych() => metody[AktywnaMetoda].zmienne;
    }
}
//sets.addSet("test");
//sets.method("test").addVariables("p");
//sets.method("test").addEquation("z*z+c+p*z");
//sets.select("test");
//sets.getEquation();
//sets.getSetList();