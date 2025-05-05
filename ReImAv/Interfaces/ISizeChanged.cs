using System;
using Avalonia.Controls;
using ReImAv.ViewModels;

namespace ReImAv.Interfaces;
public interface ISizeChanged
{
    public VMBase VM { get; }
    public void OnSizeChanged(object? sender, SizeChangedEventArgs e);
}