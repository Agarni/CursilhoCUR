using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using MCC_CUR_NET9.Views.GED;
using System.Collections.ObjectModel;
using System.Linq;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Messages;
using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Helpers;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Reflection;

namespace MCC_CUR_NET9.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public static Models.AppConfig Config { get; } = new Models.AppConfig();

    public string DatabasePath => DatabaseSettings.Instance.CurrentDatabasePath;

    public string AppVersion { get; } = ResolveAppVersion();

    [ObservableProperty]
    private ObservableCollection<Cursilho> cursilhos = new();

    [ObservableProperty]
    private Cursilho? cursilhoPadrao;

    partial void OnCursilhoPadraoChanged(Cursilho? value)
    {
        Config.CursilhoPadrao = value;
        DatabaseSettings.Instance.CursilhoPadraoId = value?.CursilhoId;
        WeakReferenceMessenger.Default.Send(new CursilhoPadraoChangedMessage(value));
    }
    public class GedNavigationItem
    {
        public required string Icon { get; init; }
        public required string Label { get; init; }
        public required Action Execute { get; init; }
    }

    [ObservableProperty]
    private object? _gedContent;

    [ObservableProperty]
    private GedNavigationItem? _selectedGedNavigationItem;

    public ObservableCollection<GedNavigationItem> GedNavigationItems { get; }

    private ResponsaveisView? _responsaveisView;
    private GruposView? _gruposView;
    private MensagensView? _mensagensView;
    private CursilhosView? _cursilhosView;

    public MainWindowViewModel()
    {
        GedNavigationItems = new ObservableCollection<GedNavigationItem>
        {
            new GedNavigationItem
            {
                Icon = "Account", Label = "Responsáveis",
                Execute = () => GedContent = _responsaveisView ??= new ResponsaveisView()
            },
            new GedNavigationItem
            {
                Icon = "AccountMultiple", Label = "Grupos",
                Execute = () => GedContent = _gruposView ??= new GruposView()
            },
            new GedNavigationItem
            {
                Icon = "Forum", Label = "Mensagens",
                Execute = () => GedContent = _mensagensView ??= new MensagensView()
            },
            new GedNavigationItem
            {
                Icon = "Calendar", Label = "Cursilho",
                Execute = () => GedContent = _cursilhosView ??= new CursilhosView()
            }
        };

        // Escuta a troca de caminho do banco para recarregar dados
        DatabaseSettings.Instance.DatabasePathChanged += async (_, _) =>
        {
            OnPropertyChanged(nameof(DatabasePath));
            await ReloadAsync();
        };

        // Carrega cursilhos e define o padrão de forma assíncrona
        _ = InitializeAsync();

        // Registra para receber mensagens de reload
        WeakReferenceMessenger.Default.Register<DatabaseChangedMessage>(this, async (r, m) =>
        {
            await ReloadAsync();
        });

        SelectedGedNavigationItem = GedNavigationItems.FirstOrDefault();
    }

    /// <summary>Força o recarregamento completo de todos os dados do banco.</summary>
    public async Task ReloadAsync()
    {
        // Descarta views cacheadas do GED para forçar recriação com novo contexto
        _responsaveisView = null;
        _gruposView = null;
        _mensagensView = null;
        _cursilhosView = null;
        GedContent = null;

        CursilhoPadrao = null;
        Cursilhos.Clear();

        await LoadCursilhosFromDatabase();

        if (CursilhoPadrao == null && Cursilhos.Count > 0)
            CursilhoPadrao = Cursilhos.FirstOrDefault();

        // Reseleciona primeiro item do GED
        SelectedGedNavigationItem = null;
        SelectedGedNavigationItem = GedNavigationItems.FirstOrDefault();
    }

    private async Task InitializeAsync()
    {
        // Popula a lista de cursilhos cadastrados do banco de dados
        await LoadCursilhosFromDatabase();

        // Define automaticamente o primeiro cursilho como padrão se nenhum estiver definido
        if (CursilhoPadrao == null && Cursilhos.Count > 0)
        {
            CursilhoPadrao = Cursilhos.FirstOrDefault();
            System.Diagnostics.Debug.WriteLine($"MainWindowViewModel: CursilhoPadrao definido como: {CursilhoPadrao?.DescricaoCursilho}");
        }
        else if (Cursilhos.Count == 0)
        {
            // Se não há cursilhos, cria um padrão
            await CriarCursilhoPadraoAsync();
        }
    }

    private async Task CriarCursilhoPadraoAsync()
    {
        try
        {
            using var context = new CursilhoDbContext();
            
            // Busca a primeira cidade para associar ao cursilho (opcional)
            var primeiraCidade = await context.Cidades.FirstOrDefaultAsync();

            var cursilhoPadrao = new Cursilho
            {
                DescricaoCursilho = "Cursilho Padrão",
                TemaCursilho = "Conhecendo Jesus Cristo",
                LemaCursilho = "Com Cristo, tudo é possível!",
                DataInicioCUR = DateTime.Now.Date,
                DataFimCUR = DateTime.Now.Date.AddDays(2),
                TaxaResponsavel = 0,
                TaxaCursilhista = 0,
                CidadeId = primeiraCidade?.CidadeId
            };

            context.Cursilhos.Add(cursilhoPadrao);
            await context.SaveChangesAsync();

            Cursilhos.Add(cursilhoPadrao);
            CursilhoPadrao = cursilhoPadrao;
            
            System.Diagnostics.Debug.WriteLine($"MainWindowViewModel: Cursilho padrão criado: {cursilhoPadrao.DescricaoCursilho}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"MainWindowViewModel: Erro ao criar cursilho padrão: {ex.Message}");
        }
    }

    partial void OnSelectedGedNavigationItemChanged(GedNavigationItem? value)
    {
        value?.Execute();
    }

    public async Task LoadCursilhosFromDatabase()
    {
        try
        {
            // Guarda o ID do cursilho padrão selecionado antes de recarregar
            var cursilhoPadraoId = CursilhoPadrao?.CursilhoId ?? DatabaseSettings.Instance.CursilhoPadraoId;
            
            using var context = new CursilhoDbContext();
            var cursilhos = await context.Cursilhos
                .Include(c => c.Cidade)
                .OrderBy(c => c.DescricaoCursilho)
                .ToListAsync();

            Cursilhos.Clear();
            foreach (var cursilho in cursilhos)
            {
                Cursilhos.Add(cursilho);
            }
            
            // Restaura a seleção do cursilho padrão pelo ID
            if (cursilhoPadraoId.HasValue)
            {
                CursilhoPadrao = Cursilhos.FirstOrDefault(c => c.CursilhoId == cursilhoPadraoId.Value);
            }

            // Se o padrão excluído não existir mais, seleciona o próximo disponível.
            if (CursilhoPadrao == null && Cursilhos.Count > 0)
            {
                CursilhoPadrao = Cursilhos.First();
            }

            // Se não houver cursilhos, limpa o padrão para forçar refresh dos cadastros dependentes.
            if (Cursilhos.Count == 0)
            {
                CursilhoPadrao = null;
            }
            
            System.Diagnostics.Debug.WriteLine($"MainWindowViewModel: Carregados {cursilhos.Count} cursilhos do banco");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao carregar cursilhos: {ex.Message}");
        }
    }

    private static string ResolveAppVersion()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var assemblyVersion = assembly.GetName().Version?.ToString();
        var fileVersion = assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version;
        var informationalVersion = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        return NormalizeVersion(fileVersion)
               ?? NormalizeVersion(assemblyVersion)
               ?? NormalizeVersion(informationalVersion)
               ?? "não disponível";
    }

    private static string? NormalizeVersion(string? rawVersion)
    {
        if (string.IsNullOrWhiteSpace(rawVersion))
            return null;

        // Remove sufixos de metadados (ex.: +build) e prerelease (ex.: -beta)
        var cleanVersion = rawVersion.Split('+')[0].Split('-')[0].Trim();

        if (Version.TryParse(cleanVersion, out var parsedVersion))
        {
            var patch = parsedVersion.Build >= 0 ? parsedVersion.Build : 0;
            return $"{parsedVersion.Major}.{parsedVersion.Minor}.{patch}";
        }

        return null;
    }
}
