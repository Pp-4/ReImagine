using System.ComponentModel;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.Intrinsics.X86;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using ReImAv.Models;
namespace ReImAv.ViewModels;

public partial class ColorsVM : VMBase
{
    public GradientVM gradient { get; set; }
    public ColorsVM()
    {
        gradient = new();
        Debug.WriteLine("and debug colors window here!!!");
    }
    public static Bitmap GetGradientPreview(int width, int height)
    {

        return MatrixToAvaloniaBitmap(Draw.MapaKolorówSIMD(Draw.CreateMatrix(width, height), new FractalGradient(Vector3.One*50,Vector3.One*50,20,20)));
    }
    public class GradientVM : INotifyPropertyChanged
    {
        public Triple Phase { get; set; }
        public Triple Frequency { get; set; }
        public int C { get; set; }
        public int D { get; set; }

        public GradientVM(Vector3 Phase, Vector3 Frequency, int C = 0, int D = 0)

        {
            this.Phase = new(Phase);
            this.Frequency = new(Frequency);
            this.C = C;
            this.D = D;
        }
        public GradientVM()
        {
            Phase = new();
            Frequency = new();
            C = 0;
            D = 0;
        }
        public class Triple(int X = 0, int Y = 0, int Z = 0)
        {
            public float X { get; set; } = X;
            public float Y { get; set; } = Y;
            public float Z { get; set; } = Z;

            public Triple(Vector3 vector) : this()
            {
                X = vector.X;
                Y = vector.Y;
                Z = vector.Z;
            }
            public Vector3 ToVector3() => new(X, Y, Z);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}