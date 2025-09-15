using System.Collections.ObjectModel;
using System.Windows.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MCC_CUR_NET9.ViewModels.Cadastros
{
    public partial class CursilhosViewModel : ObservableObject
    {
        private readonly ICidadeService _cidadeService;

        [ObservableProperty]
        private ObservableCollection<Cursilho> cursilhos = new();

        [ObservableProperty]
        private Cursilho? cursilhoSelecionado;

        [ObservableProperty]
        private Cursilho? selectedListItem;

        [ObservableProperty]
        private bool showDeleteConfirm;

        [ObservableProperty]
        private bool showDeleteBlocked;

        [ObservableProperty]
        private string deleteBlockedMessage = string.Empty;

        [ObservableProperty]
        private string pendingDeleteName = string.Empty;

        [ObservableProperty]
        private bool isNovoCursilho;

        [ObservableProperty]
        private ObservableCollection<Cidade> cidadesDisponiveis = new();

        private Cursilho? _pendingDelete;

        // Explicit ICommand properties
        public ICommand NovoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand SalvarCommand { get; }
        public ICommand CancelarCommand { get; }
        public ICommand ExcluirCommand { get; }
        public ICommand ConfirmDeleteCommand { get; }

        public CursilhosViewModel()
        {
            _cidadeService = ServiceLocator.GetService<ICidadeService>() ?? throw new InvalidOperationException("CidadeService não encontrado");

            // Carrega as cidades disponíveis
            CidadesDisponiveis = _cidadeService.GetCidadesAtivas();

            // Dados de exemplo para teste visual
            cursilhos.Add(new Cursilho 
            { 
                CursilhoId = 1, 
                DescricaoCursilho = "91º Cursilho Feminino",
                TemaCursilho = "Perseverança na Fé",
                LemaCursilho = "Com Jesus, sempre em frente!",
                DataInicioCUR = new DateTime(2024, 3, 15),
                DataFimCUR = new DateTime(2024, 3, 17),
                CidadeId = 1
            });
            
            cursilhos.Add(new Cursilho 
            { 
                CursilhoId = 2, 
                DescricaoCursilho = "90º Cursilho Masculino",
                TemaCursilho = "Coragem para Testemunhar",
                LemaCursilho = "Sede corajosos na fé!",
                DataInicioCUR = new DateTime(2024, 4, 5),
                DataFimCUR = new DateTime(2024, 4, 7),
                CidadeId = 2
            });

            // Inicializa comandos
            NovoCommand = new RelayCommand(ExecuteNovo);
            EditarCommand = new RelayCommand<Cursilho?>(ExecuteEditar);
            SalvarCommand = new RelayCommand(ExecuteSalvar);
            CancelarCommand = new RelayCommand(ExecuteCancelar);
            ExcluirCommand = new RelayCommand<Cursilho?>(ExecuteExcluir);
            ConfirmDeleteCommand = new RelayCommand(ExecuteConfirmDelete);
        }

        private void ExecuteNovo()
        {
            SelectedListItem = null;
            IsNovoCursilho = true;
            CursilhoSelecionado = new Cursilho
            {
                DataInicioCUR = DateTime.Now,
                DataFimCUR = DateTime.Now.AddDays(2),
                CidadeId = CidadesDisponiveis.FirstOrDefault()?.CidadeId ?? 0
            };
        }

        private void ExecuteEditar(Cursilho? cursilho)
        {
            if (cursilho == null) return;

            SelectedListItem = cursilho;
            IsNovoCursilho = false;

            CursilhoSelecionado = new Cursilho
            {
                CursilhoId = cursilho.CursilhoId,
                DescricaoCursilho = cursilho.DescricaoCursilho,
                TemaCursilho = cursilho.TemaCursilho,
                LemaCursilho = cursilho.LemaCursilho,
                DataInicioCUR = cursilho.DataInicioCUR,
                DataFimCUR = cursilho.DataFimCUR,
                CidadeId = cursilho.CidadeId
            };
        }

        private void ExecuteSalvar()
        {
            if (CursilhoSelecionado == null) return;

            if (SelectedListItem != null)
            {
                // Editando existente
                var idx = Cursilhos.IndexOf(SelectedListItem);
                if (idx >= 0)
                {
                    CursilhoSelecionado.CursilhoId = SelectedListItem.CursilhoId;
                    Cursilhos[idx] = CursilhoSelecionado;
                }
            }
            else
            {
                // Novo cursilho
                var novoId = Cursilhos.Count > 0 ? Cursilhos.Max(c => c.CursilhoId) + 1 : 1;
                CursilhoSelecionado.CursilhoId = novoId;
                Cursilhos.Add(CursilhoSelecionado);
            }

            CursilhoSelecionado = null;
            SelectedListItem = null;
            IsNovoCursilho = false;
        }

        private void ExecuteCancelar()
        {
            CursilhoSelecionado = null;
            SelectedListItem = null;
            IsNovoCursilho = false;
            ShowDeleteConfirm = false;
            ShowDeleteBlocked = false;
            _pendingDelete = null;
            PendingDeleteName = string.Empty;
            DeleteBlockedMessage = string.Empty;
        }

        private void ExecuteExcluir(Cursilho? cursilho)
        {
            if (cursilho == null) return;

            // Verifica vínculos que impedem exclusão
            var vinculos = new List<string>();
            if (cursilho.Grupos?.Count > 0)
                vinculos.Add("grupos associados");
            if (cursilho.Candidatos?.Count > 0)
                vinculos.Add("candidatos associados");
            if (cursilho.Responsaveis?.Count > 0)
                vinculos.Add("responsáveis associados");

            if (vinculos.Count > 0)
            {
                DeleteBlockedMessage = "Não é possível excluir: " + string.Join(", ", vinculos) + ".";
                ShowDeleteBlocked = true;
                return;
            }

            _pendingDelete = cursilho;
            PendingDeleteName = cursilho.DescricaoCursilho;
            ShowDeleteConfirm = true;
        }

        private void ExecuteConfirmDelete()
        {
            if (_pendingDelete != null && Cursilhos.Contains(_pendingDelete))
            {
                Cursilhos.Remove(_pendingDelete);
            }

            _pendingDelete = null;
            PendingDeleteName = string.Empty;
            ShowDeleteConfirm = false;
        }
    }
}