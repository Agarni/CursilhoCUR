using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.ViewModels;

public partial class ImportacaoViewModel : ObservableObject
{
    private readonly ICidadeService _cidadeService;
    private readonly ICandidatoService _candidatoService;

    [ObservableProperty] private ObservableCollection<Cursilho> _cursilhos = new();
    [ObservableProperty] private Cursilho? _cursilhoSelecionado;
    [ObservableProperty] private string? _arquivoSelecionado;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _isImporting;
    [ObservableProperty] private ObservableCollection<string> _logMessages = new();

    public ImportacaoViewModel()
    {
        _cidadeService = ServiceLocator.GetService<ICidadeService>();
        _candidatoService = ServiceLocator.GetService<ICandidatoService>();
        _ = CarregarCursilhos();
    }

    public async Task CarregarCursilhos()
    {
        await using var db = new CursilhoDbContext();
        var lista = await db.Cursilhos.Include(c => c.Cidade).OrderByDescending(c => c.CursilhoId).ToListAsync();
        Cursilhos = new ObservableCollection<Cursilho>(lista);
    }

    [RelayCommand]
    private async Task SelecionarArquivo()
    {
        // Será chamado pela View que passará o path
    }

    [RelayCommand]
    private async Task Importar()
    {
        if (CursilhoSelecionado == null)
        {
            StatusMessage = "Selecione um Cursilho antes de importar.";
            return;
        }

        if (string.IsNullOrWhiteSpace(ArquivoSelecionado))
        {
            StatusMessage = "Selecione um arquivo Excel antes de importar.";
            return;
        }

        IsImporting = true;
        LogMessages.Clear();
        StatusMessage = "Importando...";

        try
        {
            var service = ServiceLocator.GetService<ExcelImportService>();
            var result = await service.ImportarAsync(ArquivoSelecionado, CursilhoSelecionado.CursilhoId);

            foreach (var aviso in result.Avisos)
                LogMessages.Add($"⚠️ {aviso}");

            foreach (var erro in result.Erros)
                LogMessages.Add($"❌ {erro}");

            LogMessages.Add($"✅ Candidatos importados: {result.CandidatosImportados}");
            LogMessages.Add($"✅ Responsáveis importados: {result.ResponsaveisImportados}");
            LogMessages.Add($"✅ Cidades criadas: {result.CidadesCriadas}");

            // Atualiza listas e telas que dependem dos dados importados
            await _cidadeService.RecarregarCidadesAsync();
            await _candidatoService.RecarregarCandidatosAsync();

            if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
                desktop.MainWindow?.DataContext is MainWindowViewModel mainVm)
            {
                await mainVm.ReloadAsync();
            }

            StatusMessage = $"Importação concluída! {result.CandidatosImportados} candidatos, {result.ResponsaveisImportados} responsáveis.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erro na importação: {ex.Message}";
            LogMessages.Add($"❌ Exceção: {ex.Message}");
        }
        finally
        {
            IsImporting = false;
        }
    }
}
