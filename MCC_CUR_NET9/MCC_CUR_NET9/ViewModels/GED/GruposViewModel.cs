using System.Collections.ObjectModel;
using MCC_CUR_NET9.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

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
        Grupos.Where(g => CursilhoPadrao == null || g.CursilhoId == CursilhoPadrao.CursilhoId);

    private Grupo? _pendingDelete;

    public GruposViewModel()
    {
        // Dados de exemplo para teste visual
        grupos.Add(new Grupo { GrupoId = 1, Nome = "Grupo S�o Pedro", CursilhoId = 1 });
        grupos.Add(new Grupo { GrupoId = 2, Nome = "Grupo S�o Paulo", CursilhoId = 1 });
        grupos.Add(new Grupo { GrupoId = 3, Nome = "Grupo Santa Maria", CursilhoId = 2 });

        // Cursilhos de exemplo
        cursilhosDisponiveis.Add(new Cursilho { CursilhoId = 1, DescricaoCursilho = "91� Cursilho Feminino" });
        cursilhosDisponiveis.Add(new Cursilho { CursilhoId = 2, DescricaoCursilho = "90� Cursilho Masculino" });
    }

    [RelayCommand]
    private void Novo()
    {
        SelectedListItem = null;
        IsNovoGrupo = true;
        GrupoSelecionado = new Grupo();
        
        // Define o cursilho padrão automaticamente se estiver definido
        if (CursilhoPadrao != null)
        {
            GrupoSelecionado.CursilhoId = CursilhoPadrao.CursilhoId;
            GrupoSelecionado.Cursilho = CursilhoPadrao;
        }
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
    private void Salvar()
    {
        if (GrupoSelecionado == null) return;

        if (SelectedListItem != null)
        {
            // Editando existente
            var idx = Grupos.IndexOf(SelectedListItem);
            if (idx >= 0)
            {
                GrupoSelecionado.GrupoId = SelectedListItem.GrupoId;
                Grupos[idx] = GrupoSelecionado;
            }
        }
        else
        {
            // Novo grupo
            var novoId = Grupos.Count > 0 ? Grupos.Max(g => g.GrupoId) + 1 : 1;
            GrupoSelecionado.GrupoId = novoId;
            Grupos.Add(GrupoSelecionado);
        }

        // Atualiza a lista filtrada
        OnPropertyChanged(nameof(GruposFiltrados));

        GrupoSelecionado = null;
        SelectedListItem = null;
        IsNovoGrupo = false;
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
            Grupos.Remove(_pendingDelete);
        }

        // Atualiza a lista filtrada
        OnPropertyChanged(nameof(GruposFiltrados));

        _pendingDelete = null;
        PendingDeleteName = string.Empty;
        ShowDeleteConfirm = false;
    }
}