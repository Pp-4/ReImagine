using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReImagine
{
    public partial class MainWindow
    {
        internal void Inincjalizacja(Stan ŹródłoInicjalizacji) {
            ResXYNumber.Text = ŹródłoInicjalizacji.SkalaRysowania.ToString();
            DepthNumber.Text = ŹródłoInicjalizacji.MaksIteracji.ToString();
            JuliaMode.IsChecked = ŹródłoInicjalizacji.JuliaMode;
            TempRes.IsChecked = ŹródłoInicjalizacji.TempResolution;
            SelectPredefined.SelectedIndex = ŹródłoInicjalizacji.WybranyWzór;
        }
    }
}
