using System.Collections.ObjectModel;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Messages;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MCC_CUR_NET9.Services;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.ViewModels.GED;

public partial class GruposViewModel : BaseGedCrudViewModel<Grupo>
{
    [ObservableProperty]
    private ObservableCollection<Grupo> grupos = new();

    [ObservableProperty]
    private Grupo? grupoSelecionado;

    [ObservableProperty]
    private Grupo? selectedListItem;

    [ObservableProperty]
    private bool isNovoGrupo;

    [ObservableProperty]
    private ObservableCollection<Cursilho> cursilhosDisponiveis = new();

    [ObservableProperty]
    private Cursilho? cursilhoPadrao;

    partial void OnCursilhoPadraoChanged(Cursilho? value)
    {
        OnPropertyChanged(nameof(GruposFiltrados));
        AplicarCursilhoPadraoAoGrupoSelecionado();
    }

    public IEnumerable<Grupo> GruposFiltrados =>
        CursilhoPadrao == null
            ? Enumerable.Empty<Grupo>()
            : Grupos.Where(g => g.CursilhoId == CursilhoPadrao.CursilhoId);

    private readonly AppConfig? _appConfig;
    private readonly IGrupoService _grupoService;

    public GruposViewModel() : this(null)
    {
    }

    public GruposViewModel(AppConfig? config)
    {
        _appConfig = config;
        _grupoService = ServiceLocator.GetService<IGrupoService>();

        WeakReferenceMessenger.Default.Register<CursilhoPadraoChangedMessage>(this, (r, m) =>
        {
            CursilhoPadrao = m.Value;
        });

        if (_appConfig != null)
        {
            CursilhoPadrao = _appConfig.CursilhoPadrao;
            _appConfig.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_appConfig.CursilhoPadrao))
                {
                    CursilhoPadrao = _appConfig.CursilhoPadrao;
                }
            };
        }

        System.Diagnostics.Debug.WriteLine("GruposViewModel: Construtor iniciado");
        LoadDataFromDatabase();
        System.Diagnostics.Debug.WriteLine("GruposViewModel: Construtor finalizado");
    }

    [RelayCommand]
    private void Novo()
    {
        System.Diagnostics.Debug.WriteLine("GruposViewModel: Comando Novo executado");
        SelectedListItem = null;
        IsNovoGrupo = true;
        GrupoSelecionado = new Grupo();
        AplicarCursilhoPadraoAoGrupoSelecionado();
        System.Diagnostics.Debug.WriteLine($"GruposViewModel: Novo grupo criado, IsNovoGrupo={IsNovoGrupo}");
    }

    [RelayCommand]
    private void Editar(Grupo? grupo)
    {
        if (grupo == null) return;

        SelectedListItem = grupo;
        IsNovoGrupo = false;

        GrupoSelecionado = new Grupo
        {
            GrupoId = grupo.GrupoId,
            Nome = grupo.Nome,
            CursilhoId = grupo.CursilhoId
        };
    }

    [RelayCommand]
    private async Task Salvar()
    {
        if (GrupoSelecionado == null) return;

        try
        {
            System.Diagnostics.Debug.WriteLine($"GruposViewModel: Salvando grupo '{GrupoSelecionado.Nome}'");

            var grupoParaSalvar = new Grupo
            {
                GrupoId = GrupoSelecionado.GrupoId,
                Nome = GrupoSelecionado.Nome,
                CursilhoId = GrupoSelecionado.CursilhoId != 0
                    ? GrupoSelecionado.CursilhoId
                    : GrupoSelecionado.Cursilho?.CursilhoId ?? 0
            };
            
            // Salva no banco de dados primeiro
            await SaveGrupoToDatabaseAsync(grupoParaSalvar);
            
            System.Diagnostics.Debug.WriteLine("GruposViewModel: Grupo salvo no banco, atualizando UI");
            
            // Recarrega dados do banco para garantir sincronização
            LoadDataFromDatabase();

            GrupoSelecionado = null;
            SelectedListItem = null;
            IsNovoGrupo = false;
            
            System.Diagnostics.Debug.WriteLine("GruposViewModel: Salvamento concluído");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"GruposViewModel: Erro ao salvar grupo: {ex.Message}");
        }
    }

    [RelayCommand]
    private void Cancelar()
    {
        GrupoSelecionado = null;
        SelectedListItem = null;
        IsNovoGrupo = false;
        ResetCrudState();
    }

    [RelayCommand]
    private void Excluir(Grupo? grupo)
    {
        if (grupo == null) return;

        // Verifica v�nculos que impedem exclus�o
        var vinculos = new List<string>();
        if (grupo.Responsaveis?.Count > 0)
            vinculos.Add("respons�veis associados");
        if (grupo.Candidatos?.Count > 0)
            vinculos.Add("candidatos associados");

        if (vinculos.Count > 0)
        {
            DeleteBlockedMessage = "N�o � poss�vel excluir: " + string.Join(", ", vinculos) + ".";
            ShowDeleteBlocked = true;
            return;
        }

        _pendingDelete = grupo;
        PendingDeleteName = grupo.Nome;
        ShowDeleteConfirm = true;
    }

    [RelayCommand]
    private void ConfirmDelete()
    {
        if (_pendingDelete != null && Grupos.Contains(_pendingDelete))
        {
            // Remove do banco de dados
            _ = Task.Run(async () => await DeleteGrupoFromDatabaseAsync(_pendingDelete.GrupoId));
            
            Grupos.Remove(_pendingDelete);
        }

        // Atualiza a lista filtrada
        OnPropertyChanged(nameof(GruposFiltrados));

        _pendingDelete = null;
        PendingDeleteName = string.Empty;
        ShowDeleteConfirm = false;
    }

    private async void LoadDataFromDatabase()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("LoadDataFromDatabase: Iniciando carregamento");

            using var context = new MCC_CUR_NET9.Dados.CursilhoDbContext();
            var cursilhos = await context.Cursilhos
                .Include(c => c.Cidade)
                .OrderBy(c => c.DescricaoCursilho)
                .ToListAsync();

            CursilhosDisponiveis.Clear();
            foreach (var cursilho in cursilhos)
                CursilhosDisponiveis.Add(cursilho);

            AplicarCursilhoPadraoAoGrupoSelecionado();

            var grupos = await _grupoService.GetAllGruposAsync();

            Grupos.Clear();
            foreach (var grupo in grupos)
                Grupos.Add(grupo);

            OnPropertyChanged(nameof(GruposFiltrados));
            System.Diagnostics.Debug.WriteLine("LoadDataFromDatabase: Carregamento concluído");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao carregar dados: {ex.Message}");
        }
    }

    private async Task SaveGrupoToDatabaseAsync(Grupo grupo)
    {
        try
        {
            await _grupoService.SaveGrupoAsync(grupo);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao salvar grupo: {ex.Message}");
        }
    }

    private async Task DeleteGrupoFromDatabaseAsync(int grupoId)
    {
        try
        {
            await _grupoService.DeleteGrupoAsync(grupoId);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao excluir grupo: {ex.Message}");
        }
    }

    private void AplicarCursilhoPadraoAoGrupoSelecionado()
    {
        if (GrupoSelecionado == null || CursilhoPadrao == null)
            return;

        var cursilhoSelecionado = CursilhosDisponiveis.FirstOrDefault(c => c.CursilhoId == CursilhoPadrao.CursilhoId)
            ?? CursilhoPadrao;

        GrupoSelecionado.CursilhoId = cursilhoSelecionado.CursilhoId;
        GrupoSelecionado.Cursilho = cursilhoSelecionado;
    }
}
