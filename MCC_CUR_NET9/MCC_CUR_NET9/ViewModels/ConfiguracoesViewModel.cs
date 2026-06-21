using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Helpers;
using System.Diagnostics;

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

    [ObservableProperty]
    private bool _isMovendoBanco;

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
    private void AbrirPastaBanco()
    {
        var dbPath = DatabaseSettings.Instance.CurrentDatabasePath;
        var folder = Path.GetDirectoryName(dbPath);
        if (string.IsNullOrWhiteSpace(folder)) return;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = folder,
                UseShellExecute = true
            });
            StatusMensagem = "📂 Pasta do banco de dados aberta.";
            StatusSucesso = true;
        }
        catch (Exception ex)
        {
            StatusMensagem = $"❌ Erro ao abrir pasta: {ex.Message}";
            StatusSucesso = false;
        }
    }

    [RelayCommand]
    private async Task MoverBancoAsync()
    {
        if (_storageProvider == null) return;

        var options = new FolderPickerOpenOptions
        {
            Title = "Selecionar pasta de destino para o banco de dados",
            AllowMultiple = false
        };

        var result = await _storageProvider.OpenFolderPickerAsync(options);
        if (result == null || result.Count == 0) return;

        var destinoPasta = result[0].TryGetLocalPath();
        if (string.IsNullOrWhiteSpace(destinoPasta)) return;

        IsMovendoBanco = true;
        try
        {
            var dbPath = DatabaseSettings.Instance.CurrentDatabasePath;
            var nomeArquivo = Path.GetFileName(dbPath);
            var destinoCaminho = Path.Combine(destinoPasta, nomeArquivo);

            if (string.Equals(dbPath, destinoCaminho, StringComparison.OrdinalIgnoreCase))
            {
                StatusMensagem = "⚠️ A pasta de destino é a mesma da atual.";
                StatusSucesso = false;
                return;
            }

            if (File.Exists(destinoCaminho))
            {
                StatusMensagem = "⚠️ Já existe um banco de dados na pasta de destino.";
                StatusSucesso = false;
                return;
            }

            File.Copy(dbPath, destinoCaminho);
            AplicarCaminho(destinoCaminho);
            StatusMensagem = $"✅ Banco movido para: {destinoCaminho}";
            StatusSucesso = true;
        }
        catch (Exception ex)
        {
            StatusMensagem = $"❌ Erro ao mover banco: {ex.Message}";
            StatusSucesso = false;
        }
        finally
        {
            IsMovendoBanco = false;
        }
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


