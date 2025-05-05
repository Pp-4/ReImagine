using System.Diagnostics;
using ReImAv.Models;
namespace ReImAv.ViewModels.Wrappers;

/// <summary>
/// wrapper for gradient model object, used by colorVM
/// </summary>
/// <param name="gradient"></param>
public class GradientSettingsVM(GradientSettings gradient) : VMBase
{
    public GradientSettings Settings { get; } = gradient;
    //in avalonia closing window resets all controls to default ranges BEFORE unhooking them form bindings
    //if any slider had value outside its default range 0-100, that value would get clamped and propagated back to viewmodel
    private bool _windowClosed = false;
    public bool WindowClosed {get => _windowClosed; set => _windowClosed = value;}
    public float FrequencyX 
    {
        get => Settings.Frequency.X;
        set { if (!_windowClosed && SetProperty(ref Settings.Frequency.X, value)) OnPropertyChanged(nameof(FrequencyX)); }
    }
    public float FrequencyY
    {
        get => Settings.Frequency.Y;
        set { if (!_windowClosed && SetProperty(ref Settings.Frequency.Y, value)) OnPropertyChanged(nameof(FrequencyY)); }
    }
    public float FrequencyZ
    {
        get => Settings.Frequency.Z;
        set { if (!_windowClosed && SetProperty(ref Settings.Frequency.Z, value)) OnPropertyChanged(nameof(FrequencyZ)); }
    }
    public float PhaseX
    {
        get => Settings.Phase.X;
        set { if (!_windowClosed && SetProperty(ref Settings.Phase.X, value)) OnPropertyChanged(nameof(PhaseX)); }
    }
    public float PhaseY
    {
        get => Settings.Phase.Y;
        set { if (!_windowClosed && SetProperty(ref Settings.Phase.Y, value)) OnPropertyChanged(nameof(PhaseY)); }
    }
    public float PhaseZ
    {
        get => Settings.Phase.Z;
        set { if (!_windowClosed && SetProperty(ref Settings.Phase.Z, value)) OnPropertyChanged(nameof(PhaseZ)); }
    }
    public int C
    {
        get => Settings.C;
        set
        {
            if (!_windowClosed && SetProperty(ref Settings.C, value))
            {
                OnPropertyChanged(nameof(C));
                Debug.WriteLine($"C value: {Settings.C}");
            }
        }
    }
    public int D
    {
        get => Settings.D;
        set
        {
            if (!_windowClosed && SetProperty(ref Settings.D, value))
            {
                OnPropertyChanged(nameof(D));
                Debug.WriteLine($"D value: {Settings.D}");
            }
        }
    }
}