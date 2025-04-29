using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Metadata;
using ReImAv.ViewModels;

namespace ReImAv.Views;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowVM()
                
            };
            desktop.ShutdownMode = Avalonia.Controls.ShutdownMode.OnLastWindowClose;
            
        }
        base.OnFrameworkInitializationCompleted();
    }
    
}