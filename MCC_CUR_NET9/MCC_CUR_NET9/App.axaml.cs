using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Infrastructure;
using MCC_CUR_NET9.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MCC_CUR_NET9;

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
            System.Diagnostics.Debug.WriteLine("App: Iniciando inicialização do banco de dados");
            await DatabaseInitializationService.InitializeDatabaseAsync(Services.GetRequiredService<IDbContextFactory<CursilhoDbContext>>());
            System.Diagnostics.Debug.WriteLine("App: Inicialização do banco concluída");

            desktop.MainWindow = new MainWindow
            {
                DataContext = Services.GetRequiredService<ViewModels.MainWindowViewModel>()
            };
            System.Diagnostics.Debug.WriteLine("App: MainWindow criada");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"App: Erro na inicialização: {ex.Message}");
            desktop.MainWindow = new MainWindow
            {
                DataContext = Services.GetRequiredService<ViewModels.MainWindowViewModel>()
            };
        }
    }
}