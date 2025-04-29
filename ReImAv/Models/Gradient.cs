using System.Numerics;
namespace ReImAv.Models;

public class GradientSettings
{
    public Vector3 Phase;
    public Vector3 Frequency;
    public int C;
    public int D;

    public GradientSettings(Vector3 Phase, Vector3 Frequency, int C = 0, int D = 0)
    {
        this.Phase = Phase;
        this.Frequency = Frequency;
        this.C = C;
        this.D = D;
    }
    public GradientSettings()
    {
        Phase = Vector3.Zero;
        Frequency = Vector3.Zero;
        C = 0;
        D = 0;
    }
}