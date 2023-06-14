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
    public class SetExamples//wzorzec dla równań
    {
        class Zbiór
        {
            public string Nazwa { get; set; }
            public string Opis { get; set; }
            public List<ComplexNumber> Zmienne { get; set; }
            public string Wzór { get; set; }
            public Func<ComplexNumber[], ComplexNumber> Równanie { get; set; }
            public Zbiór(string nazwa, List<ComplexNumber> zmienne, string wzór, Func<ComplexNumber[], ComplexNumber> równanie, string opis = "")
            {
                this.Nazwa = nazwa;
                this.Zmienne = zmienne;
                this.Wzór = wzór;
                this.Równanie = równanie;
                this.Opis = opis;
            }
        }
        readonly Dictionary<string, Zbiór> metody;
        public string AktywnaMetoda;
        public SetExamples()
        {
            metody = new();
            this.DodajMetodę("Mandelbrot", (ComplexNumber[] n) => n[0] * n[0] + n[1]);
            AktywnaMetoda = "Mandelbrot";
            metody[AktywnaMetoda].Opis = "Zbiór Mandelbrota";
        }
        public SetExamples DodajMetodę(string nazwa, Func<ComplexNumber[], ComplexNumber> równanie)
        {
            metody.Add(nazwa, new(nazwa, new List<ComplexNumber> { new(0, 0), new(0, 0) }, "Z*Z+C", równanie));
            AktywnaMetoda = nazwa;
            return this;
        }
        public SetExamples DodajZmienną(ComplexNumber zmienna)
        {
            metody[AktywnaMetoda].Zmienne.Add(zmienna);
            return this;
        }
        public SetExamples UstawWzór(string wzór)
        {
            metody[AktywnaMetoda].Wzór = wzór;
            return this;
        }
        public String ZwróćWzór()
        {
            return metody[AktywnaMetoda].Wzór;
        }
        public SetExamples UstawRównanie(Func<ComplexNumber[], ComplexNumber> równanie)
        {
            metody[AktywnaMetoda].Równanie = równanie;
            return this;
        }
        public SetExamples UstawOpis(string opis)
        {
            metody[AktywnaMetoda].Opis = opis;
            return this;
        }
        public SetExamples Aktywuj(string nazwa = "")
        {
            AktywnaMetoda = nazwa;
            return this;
        }
        public ComplexNumber Równanie(params ComplexNumber[] a) => metody[AktywnaMetoda].Równanie(a);
        public List<string> ListaWzorów() => new(this.metody.Keys);
        public int DodatkoweZmienne() => metody[AktywnaMetoda].Zmienne.Count-2;
        public List<ComplexNumber> ListaZmiennych() => metody[AktywnaMetoda].Zmienne;
    }
}