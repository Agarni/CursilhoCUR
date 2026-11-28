using System.Text.Json;

namespace MCC_CUR_NET9.Helpers;

/// <summary>
/// Singleton que gerencia o caminho do banco de dados SQLite.
/// O caminho padrão é LocalApplicationData/MCC_CUR/cursilho.db.
/// Uma configuração customizada é persistida em LocalApplicationData/MCC_CUR/settings.json.
/// </summary>
public class DatabaseSettings
{
    // ─── Singleton ───────────────────────────────────────────────────────────
    private static DatabaseSettings? _instance;
    public static DatabaseSettings Instance => _instance ??= new DatabaseSettings();

    // ─── Evento ──────────────────────────────────────────────────────────────
    public event EventHandler? DatabasePathChanged;

    // ─── Constantes de caminho ───────────────────────────────────────────────
    private static readonly string AppDataDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MCC_CUR");

    private static readonly string SettingsFilePath = Path.Combine(AppDataDir, "settings.json");

    public static string DefaultDatabasePath => Path.Combine(AppDataDir, "cursilho.db");

    // ─── Estado ──────────────────────────────────────────────────────────────
    private string _customDatabasePath = string.Empty;
    private int? _cursilhoPadraoId;
    public int? CursilhoPadraoId
    {
        get => _cursilhoPadraoId;
        set
        {
            if (_cursilhoPadraoId != value)
            {
                _cursilhoPadraoId = value;
                SaveSettings();
            }
        }
    }

    /// <summary>Caminho efetivo usado para conectar ao banco.</summary>
    public string CurrentDatabasePath =>
        string.IsNullOrWhiteSpace(_customDatabasePath)
            ? DefaultDatabasePath
            : _customDatabasePath;

    public bool IsUsingCustomPath =>
        !string.IsNullOrWhiteSpace(_customDatabasePath) &&
        !string.Equals(_customDatabasePath, DefaultDatabasePath, StringComparison.OrdinalIgnoreCase);

    // ─── Construtor ──────────────────────────────────────────────────────────
    private DatabaseSettings()
    {
        EnsureAppDataDir();
        LoadSettings();
    }

    // ─── API pública ─────────────────────────────────────────────────────────
    public void SetCustomPath(string path)
    {
        _customDatabasePath = path;
        SaveSettings();
        DatabasePathChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ResetToDefault()
    {
        _customDatabasePath = string.Empty;
        SaveSettings();
        DatabasePathChanged?.Invoke(this, EventArgs.Empty);
    }

    // ─── Persistência ────────────────────────────────────────────────────────
    private void LoadSettings()
    {
        try
        {
            if (!File.Exists(SettingsFilePath)) return;

            var json = File.ReadAllText(SettingsFilePath);
            var settingsData = JsonSerializer.Deserialize<SettingsData>(json);
            _customDatabasePath = settingsData?.CustomDatabasePath ?? string.Empty;
            _cursilhoPadraoId = settingsData?.CursilhoPadraoId;
        }
        catch
        {
            // Falha silenciosa – usa padrão
            _customDatabasePath = string.Empty;
        }
    }

    private void SaveSettings()
    {
        try
        {
            EnsureAppDataDir();
            var settingsData = new SettingsData { CustomDatabasePath = _customDatabasePath, CursilhoPadraoId = CursilhoPadraoId };
            var json = JsonSerializer.Serialize(settingsData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsFilePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError($"DatabaseSettings: Erro ao salvar configurações: {ex.Message}");
        }
    }

    private static void EnsureAppDataDir()
    {
        if (!Directory.Exists(AppDataDir))
            Directory.CreateDirectory(AppDataDir);
    }

    // ─── Modelo de serialização ───────────────────────────────────────────────
    private class SettingsData
    {
        public string? CustomDatabasePath { get; set; }
        public int? CursilhoPadraoId { get; set; }
    }
}

