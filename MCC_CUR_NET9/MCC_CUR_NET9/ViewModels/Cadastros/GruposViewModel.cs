using System.Collections.ObjectModel;
using System.Windows.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MCC_CUR_NET9.ViewModels.Cadastros
{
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

        private Grupo? _pendingDelete;

        // Explicit ICommand properties
        public ICommand NovoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand SalvarCommand { get; }
        public ICommand CancelarCommand { get; }
        public ICommand ExcluirCommand { get; }
        public ICommand ConfirmDeleteCommand { get; }

        public GruposViewModel()
        {
            // Dados de exemplo para teste visual
            grupos.Add(new Grupo { GrupoId = 1, Nome = "Grupo São Pedro", CursilhoId = 1 });
            grupos.Add(new Grupo { GrupoId = 2, Nome = "Grupo São Paulo", CursilhoId = 1 });
            grupos.Add(new Grupo { GrupoId = 3, Nome = "Grupo Santa Maria", CursilhoId = 2 });

            // Cursilhos de exemplo
            cursilhosDisponiveis.Add(new Cursilho { CursilhoId = 1, DescricaoCursilho = "91º Cursilho Feminino" });
            cursilhosDisponiveis.Add(new Cursilho { CursilhoId = 2, DescricaoCursilho = "90º Cursilho Masculino" });

            // Inicializa comandos
            NovoCommand = new RelayCommand(ExecuteNovo);
            EditarCommand = new RelayCommand<Grupo?>(ExecuteEditar);
            SalvarCommand = new RelayCommand(ExecuteSalvar);
            CancelarCommand = new RelayCommand(ExecuteCancelar);
            ExcluirCommand = new RelayCommand<Grupo?>(ExecuteExcluir);
            ConfirmDeleteCommand = new RelayCommand(ExecuteConfirmDelete);
        }

        private void ExecuteNovo()
        {
            SelectedListItem = null;
            IsNovoGrupo = true;
            GrupoSelecionado = new Grupo();
        }

        private void ExecuteEditar(Grupo? grupo)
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

        private void ExecuteSalvar()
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

            GrupoSelecionado = null;
            SelectedListItem = null;
            IsNovoGrupo = false;
        }

        private void ExecuteCancelar()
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

        private void ExecuteExcluir(Grupo? grupo)
        {
            if (grupo == null) return;

            // Verifica vínculos que impedem exclusão
            var vinculos = new List<string>();
            if (grupo.Responsaveis?.Count > 0)
                vinculos.Add("responsáveis associados");
            if (grupo.Candidatos?.Count > 0)
                vinculos.Add("candidatos associados");

            if (vinculos.Count > 0)
            {
                DeleteBlockedMessage = "Não é possível excluir: " + string.Join(", ", vinculos) + ".";
                ShowDeleteBlocked = true;
                return;
            }

            _pendingDelete = grupo;
            PendingDeleteName = grupo.Nome;
            ShowDeleteConfirm = true;
        }

        private void ExecuteConfirmDelete()
        {
            if (_pendingDelete != null && Grupos.Contains(_pendingDelete))
            {
                Grupos.Remove(_pendingDelete);
            }

            _pendingDelete = null;
            PendingDeleteName = string.Empty;
            ShowDeleteConfirm = false;
        }
    }
}