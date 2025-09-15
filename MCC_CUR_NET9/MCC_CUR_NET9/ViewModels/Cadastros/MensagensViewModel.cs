using System.Collections.ObjectModel;
using System.Windows.Input;
using MCC_CUR_NET9.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MCC_CUR_NET9.ViewModels.Cadastros
{
    public partial class MensagensViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Mensagem> mensagens = new();

        [ObservableProperty]
        private Mensagem? mensagemSelecionada;

        [ObservableProperty]
        private Mensagem? selectedListItem;

        [ObservableProperty]
        private bool showDeleteConfirm;

        [ObservableProperty]
        private bool showDeleteBlocked;

        [ObservableProperty]
        private string deleteBlockedMessage = string.Empty;

        [ObservableProperty]
        private string pendingDeleteName = string.Empty;

        [ObservableProperty]
        private bool isNovaMensagem;

        private Mensagem? _pendingDelete;

        // Explicit ICommand properties
        public ICommand NovoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand SalvarCommand { get; }
        public ICommand CancelarCommand { get; }
        public ICommand ExcluirCommand { get; }
        public ICommand ConfirmDeleteCommand { get; }

        public MensagensViewModel()
        {
            // Dados de exemplo para teste visual
            mensagens.Add(new Mensagem { MensagemId = 1, NomeMensagem = "Conhece-te a Ti Mesmo", EhMeditacao = false, MensagemAtiva = true });
            mensagens.Add(new Mensagem { MensagemId = 2, NomeMensagem = "Estudo do Ambiente", EhMeditacao = false, MensagemAtiva = true });
            mensagens.Add(new Mensagem { MensagemId = 3, NomeMensagem = "Cristianismo em Ação", EhMeditacao = false, MensagemAtiva = true });
            mensagens.Add(new Mensagem { MensagemId = 4, NomeMensagem = "Meditação da Manhã", EhMeditacao = true, MensagemAtiva = true });
            mensagens.Add(new Mensagem { MensagemId = 5, NomeMensagem = "Meditação da Tarde", EhMeditacao = true, MensagemAtiva = false });

            // Inicializa comandos
            NovoCommand = new RelayCommand(ExecuteNovo);
            EditarCommand = new RelayCommand<Mensagem?>(ExecuteEditar);
            SalvarCommand = new RelayCommand(ExecuteSalvar);
            CancelarCommand = new RelayCommand(ExecuteCancelar);
            ExcluirCommand = new RelayCommand<Mensagem?>(ExecuteExcluir);
            ConfirmDeleteCommand = new RelayCommand(ExecuteConfirmDelete);
        }

        private void ExecuteNovo()
        {
            SelectedListItem = null;
            IsNovaMensagem = true;
            MensagemSelecionada = new Mensagem
            {
                EhMeditacao = false,
                MensagemAtiva = true
            };
        }

        private void ExecuteEditar(Mensagem? mensagem)
        {
            if (mensagem == null) return;

            SelectedListItem = mensagem;
            IsNovaMensagem = false;

            MensagemSelecionada = new Mensagem
            {
                MensagemId = mensagem.MensagemId,
                NomeMensagem = mensagem.NomeMensagem,
                EhMeditacao = mensagem.EhMeditacao,
                MensagemAtiva = mensagem.MensagemAtiva
            };
        }

        private void ExecuteSalvar()
        {
            if (MensagemSelecionada == null) return;

            if (SelectedListItem != null)
            {
                // Editando existente
                var idx = Mensagens.IndexOf(SelectedListItem);
                if (idx >= 0)
                {
                    MensagemSelecionada.MensagemId = SelectedListItem.MensagemId;
                    Mensagens[idx] = MensagemSelecionada;
                }
            }
            else
            {
                // Nova mensagem
                var novoId = Mensagens.Count > 0 ? Mensagens.Max(m => m.MensagemId) + 1 : 1;
                MensagemSelecionada.MensagemId = novoId;
                Mensagens.Add(MensagemSelecionada);
            }

            MensagemSelecionada = null;
            SelectedListItem = null;
            IsNovaMensagem = false;
        }

        private void ExecuteCancelar()
        {
            MensagemSelecionada = null;
            SelectedListItem = null;
            IsNovaMensagem = false;
            ShowDeleteConfirm = false;
            ShowDeleteBlocked = false;
            _pendingDelete = null;
            PendingDeleteName = string.Empty;
            DeleteBlockedMessage = string.Empty;
        }

        private void ExecuteExcluir(Mensagem? mensagem)
        {
            if (mensagem == null) return;

            // Verifica vínculos que impedem exclusão
            var vinculos = new List<string>();
            if (mensagem.Responsaveis?.Count > 0)
                vinculos.Add("responsáveis associados");

            if (vinculos.Count > 0)
            {
                DeleteBlockedMessage = "Não é possível excluir: " + string.Join(", ", vinculos) + ".";
                ShowDeleteBlocked = true;
                return;
            }

            _pendingDelete = mensagem;
            PendingDeleteName = mensagem.NomeMensagem;
            ShowDeleteConfirm = true;
        }

        private void ExecuteConfirmDelete()
        {
            if (_pendingDelete != null && Mensagens.Contains(_pendingDelete))
            {
                Mensagens.Remove(_pendingDelete);
            }

            _pendingDelete = null;
            PendingDeleteName = string.Empty;
            ShowDeleteConfirm = false;
        }
    }
}