using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Helpers;

namespace MCC_CUR_NET9.ViewModels;

public partial class ConfiguracoesViewModel : ObservableObject
{
    public string CaminhoDefault { get; } = DatabaseSettings.DefaultDatabasePath;

    [ObservableProperty]
    private string _caminhoAtual = DatabaseSettings.Instance.CurrentDatabasePath;

    [ObservableProperty]
    private bool _usandoCaminhoCustom = DatabaseSettings.Instance.IsUsingCustomPath;

    [ObservableProperty]
    private string _statusMensagem = string.Empty;

    [ObservableProperty]
    private bool _statusSucesso = true;

    // Referência para janela — injetada pela View
    private IStorageProvider? _storageProvider;

    public void SetStorageProvider(IStorageProvider storageProvider)
    {
        _storageProvider = storageProvider;
    }

    [RelayCommand]
    private async Task SelecionarBancoAsync()
    {
        if (_storageProvider == null) return;

        var options = new FilePickerOpenOptions
        {
            Title = "Selecionar banco de dados",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Banco de dados SQLite")
                {
                    Patterns = new[] { "*.db", "*.sqlite", "*.sqlite3" }
                },
                new FilePickerFileType("Todos os arquivos")
                {
                    Patterns = new[] { "*.*" }
                }
            }
        };

        var result = await _storageProvider.OpenFilePickerAsync(options);
        if (result == null || result.Count == 0) return;

        var path = result[0].TryGetLocalPath();
        if (string.IsNullOrWhiteSpace(path)) return;

        AplicarCaminho(path);
    }

    [RelayCommand]
    private void RedefinirPadrao()
    {
        DatabaseSettings.Instance.ResetToDefault();
        AtualizarEstado();
        StatusMensagem = "✅ Caminho redefinido para o padrão.";
        StatusSucesso = true;
    }

    private void AplicarCaminho(string path)
    {
        try
        {
            DatabaseSettings.Instance.SetCustomPath(path);
            AtualizarEstado();
            StatusMensagem = "✅ Novo banco de dados carregado com sucesso.";
            StatusSucesso = true;
        }
        catch (Exception ex)
        {
            StatusMensagem = $"❌ Erro ao aplicar caminho: {ex.Message}";
            StatusSucesso = false;
        }
    }

    private void AtualizarEstado()
    {
        CaminhoAtual = DatabaseSettings.Instance.CurrentDatabasePath;
        UsandoCaminhoCustom = DatabaseSettings.Instance.IsUsingCustomPath;
    }
}


