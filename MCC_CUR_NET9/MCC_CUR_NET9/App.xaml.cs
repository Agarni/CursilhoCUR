using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using System.Windows;
using MCC_CUR_NET9.Data;
using MCC_CUR_NET9.Services;
using MCC_CUR_NET9.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace MCC_CUR_NET9;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private IHost? _host;

    protected override void OnStartup(StartupEventArgs e)
    {
        // Configuração do Host
        _host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((context, config) =>
            {
                config.SetBasePath(AppDomain.CurrentDomain.BaseDirectory);
                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                // Entity Framework
                services.AddDbContext<DBCursilho>(options =>
                {
                    var connectionString = context.Configuration.GetConnectionString("DefaultConnection");
                    if (string.IsNullOrEmpty(connectionString))
                    {
                        var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "MCC_CUR.db");
                        connectionString = $"Data Source={dbPath}";
                    }
                    options.UseSqlite(connectionString);
                });

                // Services
                services.AddScoped<IDataService, DataService>();
                services.AddScoped<IPdfReportService, PdfReportService>();

                // ViewModels
                services.AddTransient<ImpressaoCrachasViewModel>();
                services.AddTransient<ImpressoesViewModel>();

                // Don't register MainWindow in DI container since it needs IServiceProvider
            })
            .Build();

        // Inicializar o banco de dados
        using (var scope = _host.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<DBCursilho>();
            context.Database.EnsureCreated();
        }

        // Abrir a janela principal - Create MainWindow manually passing the service provider
        var mainWindow = new MainWindow(_host.Services);
        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }
}

