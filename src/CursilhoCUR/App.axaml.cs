using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CursilhoCUR.Dados;
using CursilhoCUR.Infrastructure;
using CursilhoCUR.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CursilhoCUR;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Services = DependencyInjection.ConfigureServices();
            ServiceLocator.Initialize(Services);

            InitializeAsync(desktop);
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static async void InitializeAsync(IClassicDesktopStyleApplicationLifetime desktop)
    {
        try
        {
            await DatabaseInitializationService.InitializeDatabaseAsync(Services.GetRequiredService<IDbContextFactory<CursilhoDbContext>>());

            desktop.MainWindow = new MainWindow
            {
                DataContext = Services.GetRequiredService<ViewModels.MainWindowViewModel>()
            };
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"App: Erro na inicialização: {ex.Message}");
            desktop.MainWindow = new MainWindow
            {
                DataContext = Services.GetRequiredService<ViewModels.MainWindowViewModel>()
            };
        }
    }
}