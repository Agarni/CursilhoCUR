using System.Collections.ObjectModel;
using System.Windows.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MCC_CUR_NET9.ViewModels.GED
{
    public partial class ResponsaveisViewModel : ObservableObject
    {
        // Filtro de busca
        public string FiltroTexto { get; set; } = string.Empty;

        // Construtor público sem parâmetros para Avalonia
        public ResponsaveisViewModel() : this(null) {}



        private readonly Models.AppConfig? appConfig;

        public IEnumerable<Responsavel> ResponsaveisFiltrados =>
            Responsaveis.Where(r =>
                (CursilhoPadrao == null || r.CursilhoId == CursilhoPadrao.CursilhoId)
                && (string.IsNullOrWhiteSpace(FiltroTexto)
                    || (!string.IsNullOrEmpty(r.Nome) && r.Nome.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase))
                    || (!string.IsNullOrEmpty(r.Telefones) && r.Telefones.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase))
                )
            );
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
                    OnPropertyChanged(nameof(ResponsaveisFiltrados));
                }
            }
        }
    public ObservableCollection<Responsavel> Responsaveis { get; set; } = new();

    public Responsavel? ResponsavelSelecionado { get; set; }

    public Responsavel? SelectedListItem { get; set; }

    public bool ShowDeleteConfirm { get; set; }

    public bool ShowDeleteBlocked { get; set; }

    public string DeleteBlockedMessage { get; set; } = string.Empty;

    public string PendingDeleteName { get; set; } = string.Empty;

    public bool IsNovoResponsavel { get; set; }

    public ObservableCollection<Cidade> CidadesDisponiveis { get; set; } = new();

        private Responsavel? _pendingDelete;
        private readonly ICidadeService _cidadeService;

        // Opções para ComboBoxes
        public Array SexoOptions => Enum.GetValues(typeof(Sexo));
        public Array EstadoCivilOptions => Enum.GetValues(typeof(EstadoCivil));
        public Array EscolaridadeOptions => Enum.GetValues(typeof(NivelEscolaridade));
        public Array TipoFuncaoOptions => Enum.GetValues(typeof(TipoFuncao));
        public Array EquipeOptions => Enum.GetValues(typeof(Equipe));

        // Explicit ICommand properties to avoid designer/source-generator warnings
        public ICommand NovoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand SalvarCommand { get; }
        public ICommand CancelarCommand { get; }
        public ICommand ExcluirCommand { get; }
        public ICommand ConfirmDeleteCommand { get; }

    public ResponsaveisViewModel(Models.AppConfig? config = null)
        {
            appConfig = config;
            // Atualiza lista filtrada ao mudar filtro ou coleção
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(FiltroTexto) || e.PropertyName == nameof(Responsaveis))
                {
                    OnPropertyChanged(nameof(ResponsaveisFiltrados));
                }
            };
            // Inicializa o serviço de cidades
            _cidadeService = ServiceLocator.GetService<ICidadeService>();
            // Carrega cidades disponíveis
            CidadesDisponiveis = _cidadeService.GetCidadesAtivas();
            // Assina eventos de mudança de cidades
            _cidadeService.CidadeChanged += OnCidadeChanged;
            // Dados de exemplo para teste visual
            Responsaveis.Add(new Responsavel { Id = 1, Nome = "Maria Silva", Email = "maria@email.com", Telefones = "(11) 99999-0000", Profissao = "Professora", CursilhoId = 0 });
            Responsaveis.Add(new Responsavel { Id = 2, Nome = "João Souza", Email = "joao@email.com", Telefones = "(21) 98888-1111", Profissao = "Engenheiro", CursilhoId = 1 });
            // Inicializa comandos explicitamente
            NovoCommand = new RelayCommand(ExecuteNovo);
            EditarCommand = new RelayCommand<Responsavel?>(ExecuteEditar);
            SalvarCommand = new RelayCommand(ExecuteSalvar);
            CancelarCommand = new RelayCommand(ExecuteCancelar);
            ExcluirCommand = new RelayCommand<Responsavel?>(ExecuteExcluir);
            ConfirmDeleteCommand = new RelayCommand(ExecuteConfirmDelete);
            // Assina mudanças do cursilho padrão global
            if (appConfig != null)
            {
                appConfig.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(appConfig.CursilhoPadrao))
                    {
                        OnPropertyChanged(nameof(ResponsaveisFiltrados));
                    }
                };
            }
        }

        private void OnCidadeChanged(object? sender, CidadeChangedEventArgs e)
        {
            // Atualiza a lista de cidades quando houver mudanças
            CidadesDisponiveis = _cidadeService.GetCidadesAtivas();
        }

        // Métodos chamados pelos comandos
        private void ExecuteNovo()
        {
            SelectedListItem = null; // Indica que é um novo responsável
            IsNovoResponsavel = true;
            ResponsavelSelecionado = new Responsavel();
            if (CursilhoPadrao != null)
            {
                ResponsavelSelecionado.CursilhoId = CursilhoPadrao.CursilhoId;
            }
        }

        private void ExecuteEditar(Responsavel? responsavel)
        {
            if (responsavel == null) return;

            SelectedListItem = responsavel; // Guarda referência do item original
            IsNovoResponsavel = false;

            // Copiar campos para edição (evitar editar por referência)
            ResponsavelSelecionado = new Responsavel
            {
                Id = responsavel.Id,
                CursilhoId = responsavel.CursilhoId,
                Nome = responsavel.Nome,
                DataNascimento = responsavel.DataNascimento,
                SexoPessoa = responsavel.SexoPessoa,
                Email = responsavel.Email,
                Telefones = responsavel.Telefones,
                EstadoCivil = responsavel.EstadoCivil,
                Profissao = responsavel.Profissao,
                Escolaridade = responsavel.Escolaridade,
                NomeCracha = responsavel.NomeCracha,
                TipoFuncao = responsavel.TipoFuncao,
                Funcao = responsavel.Funcao,
                Equipe = responsavel.Equipe,
                EquipeFuncional = responsavel.EquipeFuncional,
                NomeCUR = responsavel.NomeCUR,
                MensagemId = responsavel.MensagemId,
                GrupoId = responsavel.GrupoId,
                CidadeId = responsavel.CidadeId,
                EhResponsavelGrupo = responsavel.EhResponsavelGrupo
            };
        }

        private void ExecuteSalvar()
        {
            if (ResponsavelSelecionado == null)
                return;

            // Verifica se é edição (SelectedListItem não é null) ou novo registro
            if (SelectedListItem != null)
            {
                // Editando existente -> substituir na coleção para notificar UI
                var idx = Responsaveis.IndexOf(SelectedListItem);
                if (idx >= 0)
                {
                    ResponsavelSelecionado.Id = SelectedListItem.Id; // manter Id original
                    Responsaveis[idx] = ResponsavelSelecionado;
                }
            }
            else
            {
                // Novo responsável -> gerar novo ID e adicionar à coleção
                var novoId = Responsaveis.Count > 0 ? Responsaveis.Max(r => r.Id) + 1 : 1;
                ResponsavelSelecionado.Id = novoId;
                Responsaveis.Add(ResponsavelSelecionado);
            }

            // Atualiza lista filtrada para refletir edição
            OnPropertyChanged(nameof(ResponsaveisFiltrados));

            // Fecha popup e limpa seleção
            ResponsavelSelecionado = null;
            SelectedListItem = null;
        }

        private void ExecuteCancelar()
        {
            // Fecha popups/overlays e limpa estado
            ResponsavelSelecionado = null;
            SelectedListItem = null;
            IsNovoResponsavel = false;
            ShowDeleteConfirm = false;
            ShowDeleteBlocked = false;
            _pendingDelete = null;
            PendingDeleteName = string.Empty;
            DeleteBlockedMessage = string.Empty;
        }

        private void ExecuteExcluir(Responsavel? responsavel)
        {
            if (responsavel == null)
                return;

            // Verifica vínculos que impedem exclusão (ajuste conforme regras do domínio)
            var vinculos = new List<string>();
            if (responsavel.CursilhoId != 0)
                vinculos.Add("cursilo associado");
            if (responsavel.MensagemId.HasValue)
                vinculos.Add("mensagem associada");

            if (vinculos.Count > 0)
            {
                DeleteBlockedMessage = "Não é possível excluir: " + string.Join(", ", vinculos) + ".";
                ShowDeleteBlocked = true;
                return;
            }

            // Confirma exclusão
            _pendingDelete = responsavel;
            PendingDeleteName = responsavel.Nome ?? "Responsável";
            ShowDeleteConfirm = true;
        }

        private void ExecuteConfirmDelete()
        {
            if (_pendingDelete != null && Responsaveis.Contains(_pendingDelete))
            {
                Responsaveis.Remove(_pendingDelete);
            }

            // Atualiza lista filtrada
            OnPropertyChanged(nameof(ResponsaveisFiltrados));

            _pendingDelete = null;
            PendingDeleteName = string.Empty;
            ShowDeleteConfirm = false;
        }
    }
}
