using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Services;
using MCC_CUR_NET9.ViewModels;
using MCC_CUR_NET9.ViewModels.GED;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MCC_CUR_NET9.Infrastructure;

public static class DependencyInjection
{
    public static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        // DbContext
        services.AddDbContextFactory<CursilhoDbContext>(options =>
        {
            var databasePath = Helpers.DatabaseSettings.Instance.CurrentDatabasePath;
            var directory = Path.GetDirectoryName(databasePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);
            options.UseSqlite($"Data Source={databasePath}");
        });

        // Services
        services.AddSingleton<ICidadeService, CidadeService>();
        services.AddSingleton<ICandidatoService, CandidatoService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IPdfReportService, PdfReportService>();
        services.AddSingleton<IPdfExportService, PdfExportService>();
        services.AddSingleton<IGrupoService, GrupoService>();
        services.AddSingleton<IMensagemService, MensagemService>();
        services.AddTransient<ExcelImportService>();

        // ViewModels que o App resolve diretamente
        services.AddSingleton<MainWindowViewModel>();

        return services.BuildServiceProvider();
    }
}
