using CommunityToolkit.Mvvm.ComponentModel;
using MCC_CUR_NET9.Views.GED;
using System.Collections.ObjectModel;
using System.Linq;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Dados;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public static Models.AppConfig Config { get; } = new Models.AppConfig();
    [ObservableProperty]
    private ObservableCollection<Cursilho> cursilhos = new();

    [ObservableProperty]
    private Cursilho? cursilhoPadrao;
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

        // Popula a lista de cursilhos cadastrados do banco de dados
        LoadCursilhosFromDatabase();

        // Define automaticamente o primeiro cursilho como padrão se nenhum estiver definido
        if (CursilhoPadrao == null && Cursilhos.Count > 0)
        {
            CursilhoPadrao = Cursilhos.FirstOrDefault();
        }

        SelectedGedNavigationItem = GedNavigationItems.FirstOrDefault();
    }

    partial void OnSelectedGedNavigationItemChanged(GedNavigationItem? value)
    {
        value?.Execute();
    }

    private async void LoadCursilhosFromDatabase()
    {
        try
        {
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
        }
        catch (Exception ex)
        {
            // Log error (você pode implementar um sistema de logging mais robusto)
            System.Diagnostics.Debug.WriteLine($"Erro ao carregar cursilhos: {ex.Message}");
        }
    }
}
