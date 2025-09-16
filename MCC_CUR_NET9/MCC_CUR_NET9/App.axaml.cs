using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MCC_CUR_NET9.Dados;

namespace MCC_CUR_NET9;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override async void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("App: Iniciando inicialização do banco de dados");
                // Inicializa o banco de dados antes de criar a janela principal
                await DatabaseInitializationService.InitializeDatabaseAsync();
                System.Diagnostics.Debug.WriteLine("App: Inicialização do banco concluída");
                
                desktop.MainWindow = new MainWindow();
                System.Diagnostics.Debug.WriteLine("App: MainWindow criada");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"App: Erro na inicialização: {ex.Message}");
                // Even if database initialization fails, create the main window
                desktop.MainWindow = new MainWindow();
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}