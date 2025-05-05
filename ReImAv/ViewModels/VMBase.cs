using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
namespace ReImAv.ViewModels;

public abstract class VMBase() : ObservableObject
{
    internal VMBase? _parent;
    private PixelSize _imgDims;
    public VMBase(VMBase parent) : this() => _parent = parent;
    public PixelSize ImageDims { get => _imgDims; set { if (SetProperty(ref _imgDims, value)) UpdateImage(); } }
    public class OpenWindow<T>(Func<T> windowFactory) : ICommand where T : Window, new()
    {
        private T? window;
        private readonly Func<T> _windowFactory = windowFactory;
        public event EventHandler? CanExecuteChanged;//what to do with you ? hmmm...

        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter)
        {
            if (window is null || !window.IsLoaded)
            {
                RaiseCanExecuteChanged();
                window = _windowFactory();
                window.Show();
            }
            else window.Activate();
        }
        private void RaiseCanExecuteChanged()// not used for anything atm
        {
            this.CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    internal virtual void UpdateImage() => throw new NotImplementedException();
}