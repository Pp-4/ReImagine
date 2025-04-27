using System;
using Avalonia.Controls;
namespace ReImAv.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Closed += Exit;
    }
    private void Exit(object? sender, EventArgs e)
    {
    }
}