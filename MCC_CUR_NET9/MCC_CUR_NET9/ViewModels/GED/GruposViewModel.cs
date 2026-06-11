using System.Collections.ObjectModel;
using MCC_CUR_NET9.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Dados;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.ViewModels.GED;

public partial class GruposViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Grupo> grupos = new();

    [ObservableProperty]
    private Grupo? grupoSelecionado;

    [ObservableProperty]
    private Grupo? selectedListItem;

    [ObservableProperty]
    private bool showDeleteConfirm;

    [ObservableProperty]
    private bool showDeleteBlocked;

    [ObservableProperty]
    private string deleteBlockedMessage = string.Empty;

    [ObservableProperty]
    private string pendingDeleteName = string.Empty;

    [ObservableProperty]
    private bool isNovoGrupo;

    [ObservableProperty]
    private ObservableCollection<Cursilho> cursilhosDisponiveis = new();

    private Cursilho? cursilhoPadrao;
    public Cursilho? CursilhoPadrao
    {
        get => cursilhoPadrao;
        set
        {
            if (cursilhoPadrao != value)
            {
                cursilhoPadrao = value;
                OnPropertyChanged(nameof(CursilhoPadrao));
                OnPropertyChanged(nameof(GruposFiltrados));
            }
        }
    }

    public IEnumerable<Grupo> GruposFiltrados =>
        CursilhoPadrao == null
            ? Enumerable.Empty<Grupo>()
            : Grupos.Where(g => g.CursilhoId == CursilhoPadrao.CursilhoId);

    private Grupo? _pendingDelete;

    public GruposViewModel()
    {
        System.Diagnostics.Debug.WriteLine("GruposViewModel: Construtor iniciado");
        // Carrega dados do banco de dados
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
        
        // Define o cursilho padrão automaticamente se estiver definido
        if (CursilhoPadrao != null)
        {
            GrupoSelecionado.CursilhoId = CursilhoPadrao.CursilhoId;
            GrupoSelecionado.Cursilho = CursilhoPadrao;
        }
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
            
            // Salva no banco de dados primeiro
            await SaveGrupoToDatabaseAsync(GrupoSelecionado);
            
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
        ShowDeleteConfirm = false;
        ShowDeleteBlocked = false;
        _pendingDelete = null;
        PendingDeleteName = string.Empty;
        DeleteBlockedMessage = string.Empty;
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
            using var context = new CursilhoDbContext();
            
            // Carrega cursilhos disponíveis
            var cursilhos = await context.Cursilhos
                .Include(c => c.Cidade)
                .OrderBy(c => c.DescricaoCursilho)
                .ToListAsync();

            System.Diagnostics.Debug.WriteLine($"LoadDataFromDatabase: Encontrados {cursilhos.Count} cursilhos");

            CursilhosDisponiveis.Clear();
            foreach (var cursilho in cursilhos)
            {
                CursilhosDisponiveis.Add(cursilho);
            }

            // Carrega grupos existentes
            var grupos = await context.Grupos
                .Include(g => g.Cursilho)
                .OrderBy(g => g.Nome)
                .ToListAsync();

            System.Diagnostics.Debug.WriteLine($"LoadDataFromDatabase: Encontrados {grupos.Count} grupos");

            Grupos.Clear();
            foreach (var grupo in grupos)
            {
                Grupos.Add(grupo);
            }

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
            using var context = new CursilhoDbContext();
            
            if (grupo.GrupoId == 0)
            {
                // Novo grupo
                context.Grupos.Add(grupo);
            }
            else
            {
                // Grupo existente
                context.Grupos.Update(grupo);
            }

            await context.SaveChangesAsync();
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
            using var context = new CursilhoDbContext();
            var grupo = await context.Grupos.FindAsync(grupoId);
            if (grupo != null)
            {
                context.Grupos.Remove(grupo);
                await context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao excluir grupo: {ex.Message}");
        }
    }
}
