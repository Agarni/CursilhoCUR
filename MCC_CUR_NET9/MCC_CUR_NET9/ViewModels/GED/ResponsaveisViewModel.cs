using System.Collections.ObjectModel;
using System.Windows.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Converters;
using MCC_CUR_NET9.Dados;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.ViewModels.GED
{
    public partial class ResponsaveisViewModel : ObservableObject
    {
        // Filtro de busca
        [ObservableProperty]
        private string filtroTexto = string.Empty;

        partial void OnFiltroTextoChanged(string value)
        {
            OnPropertyChanged(nameof(ResponsaveisFiltrados));
        }

        // Filtro por equipe: "Todos", "Vanguarda", "Retaguarda"
        [ObservableProperty]
        private string filtroEquipe = "Todos";

        partial void OnFiltroEquipeChanged(string value)
        {
            var normalized = NormalizeFiltroEquipe(value);
            if (!string.Equals(value, normalized, StringComparison.Ordinal))
            {
                filtroEquipe = normalized;
                OnPropertyChanged(nameof(FiltroEquipe));
            }

            OnPropertyChanged(nameof(ResponsaveisFiltrados));
        }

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
                && MatchEquipeFilter(r)
            ).OrderBy(r => r.Nome);

        private bool MatchEquipeFilter(Responsavel r)
        {
            var filter = NormalizeFiltroEquipe(FiltroEquipe);
            return filter switch
            {
                "Vanguarda" => r.Equipe is Equipe.Vanguarda or Equipe.AuxiliarVanguarda,
                "Retaguarda" => r.Equipe is Equipe.Retaguarda or Equipe.AuxiliarRetaguarda,
                _ => true
            };
        }

        private static string NormalizeFiltroEquipe(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "Todos";

            if (value.Equals("Vanguarda", StringComparison.OrdinalIgnoreCase))
                return "Vanguarda";

            if (value.Equals("Retaguarda", StringComparison.OrdinalIgnoreCase))
                return "Retaguarda";

            return "Todos";
        }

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
                    OnPropertyChanged(nameof(GruposParaResponsavel));
                }
            }
        }
    public ObservableCollection<Responsavel> Responsaveis { get; set; } = new();

    [ObservableProperty]
    private Responsavel? responsavelSelecionado;

    [ObservableProperty]
    private Responsavel? selectedListItem;

    [ObservableProperty]
    private bool showDeleteConfirm;

    [ObservableProperty]
    private bool showDeleteBlocked;

    [ObservableProperty]
    private string deleteBlockedMessage = string.Empty;

    [ObservableProperty]
    private string pendingDeleteName = string.Empty;

    [ObservableProperty]
    private bool isNovoResponsavel;

    public ObservableCollection<Cidade> CidadesDisponiveis { get; set; } = new();
    public ObservableCollection<Grupo> GruposDisponiveis { get; set; } = new();

    // Sentinela que representa "sem grupo" (GrupoId = 0 não existe no banco)
    private static readonly Grupo _nenhumGrupo = new Grupo { GrupoId = 0, Nome = "— Nenhum grupo —" };

    public IEnumerable<Grupo> GruposParaResponsavel =>
        Enumerable.Repeat(_nenhumGrupo, 1)
            .Concat(GruposDisponiveis.Where(g =>
                CursilhoPadrao == null || g.CursilhoId == CursilhoPadrao.CursilhoId));

    [ObservableProperty]
    private Grupo? grupoSelecionadoResponsavel;

        private Responsavel? _pendingDelete;
        private readonly ICidadeService _cidadeService;

        // Opções para ComboBoxes
        public Array SexoOptions { get; } = EnumHelper.GetValues<Sexo>();
        public Array EstadoCivilOptions { get; } = EnumHelper.GetValues<EstadoCivil>();
        public Array EscolaridadeOptions { get; } = EnumHelper.GetValues<NivelEscolaridade>();
        public Array TipoFuncaoOptions { get; } = EnumHelper.GetValues<TipoFuncao>();
        public Array EquipeOptions { get; } = EnumHelper.GetValues<Equipe>();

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
            // Carrega dados do banco de dados
            CarregarGruposDisponiveis();
            LoadResponsaveisFromDatabase();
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
        partial void OnGrupoSelecionadoResponsavelChanged(Grupo? value)
        {
            if (ResponsavelSelecionado == null) return;
            ResponsavelSelecionado.GrupoId = (value == null || value.GrupoId == 0) ? null : value.GrupoId;
        }

        private void CarregarGruposDisponiveis()
        {
            try
            {
                using var context = new CursilhoDbContext();
                var grupos = context.Grupos.OrderBy(g => g.Nome).ToList();
                GruposDisponiveis.Clear();
                foreach (var g in grupos)
                    GruposDisponiveis.Add(g);
                OnPropertyChanged(nameof(GruposParaResponsavel));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar grupos: {ex.Message}");
            }
        }

        private void ExecuteNovo()
        {
            SelectedListItem = null; // Indica que é um novo responsável
            IsNovoResponsavel = true;
            CarregarGruposDisponiveis();
            GrupoSelecionadoResponsavel = _nenhumGrupo;
            ResponsavelSelecionado = new Responsavel();
            
            // Configura CursilhoId
            if (CursilhoPadrao != null)
            {
                ResponsavelSelecionado.CursilhoId = CursilhoPadrao.CursilhoId;
                System.Diagnostics.Debug.WriteLine($"ExecuteNovo: CursilhoId definido como {CursilhoPadrao.CursilhoId} ({CursilhoPadrao.DescricaoCursilho})");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("ExecuteNovo: ERRO - CursilhoPadrao é null!");
            }
            
            // Configura uma cidade padrão se disponível
            if (CidadesDisponiveis.Any())
            {
                ResponsavelSelecionado.CidadeId = CidadesDisponiveis.First().CidadeId;
                System.Diagnostics.Debug.WriteLine($"ExecuteNovo: CidadeId definido como {CidadesDisponiveis.First().CidadeId} ({CidadesDisponiveis.First().NomeCidade})");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("ExecuteNovo: ERRO - Nenhuma cidade disponível!");
            }
            
            System.Diagnostics.Debug.WriteLine($"ExecuteNovo: Responsável criado - CursilhoId: {ResponsavelSelecionado.CursilhoId}, CidadeId: {ResponsavelSelecionado.CidadeId}");
        }

        private void ExecuteEditar(Responsavel? responsavel)
        {
            if (responsavel == null) return;

            SelectedListItem = responsavel; // Guarda referência do item original
            IsNovoResponsavel = false;
            CarregarGruposDisponiveis();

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

            GrupoSelecionadoResponsavel = responsavel.GrupoId.HasValue
                ? GruposParaResponsavel.FirstOrDefault(g => g.GrupoId == responsavel.GrupoId.Value) ?? _nenhumGrupo
                : _nenhumGrupo;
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
                // Novo responsável -> adicionar à coleção temporariamente
                Responsaveis.Add(ResponsavelSelecionado);
            }

            // Salva no banco de dados
            _ = Task.Run(async () => await SaveResponsavelToDatabaseAsync(ResponsavelSelecionado));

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
            GrupoSelecionadoResponsavel = null;
        }

        private void ExecuteExcluir(Responsavel? responsavel)
        {
            if (responsavel == null)
                return;


            // Confirma exclusão
            _pendingDelete = responsavel;
            PendingDeleteName = responsavel.Nome ?? "Responsável";
            ShowDeleteConfirm = true;
        }

        private void ExecuteConfirmDelete()
        {
            if (_pendingDelete != null && Responsaveis.Contains(_pendingDelete))
            {
                // Remove do banco de dados
                _ = Task.Run(async () => await DeleteResponsavelFromDatabaseAsync(_pendingDelete.Id));
                
                Responsaveis.Remove(_pendingDelete);
            }

            // Atualiza lista filtrada
            OnPropertyChanged(nameof(ResponsaveisFiltrados));

            _pendingDelete = null;
            PendingDeleteName = string.Empty;
            ShowDeleteConfirm = false;
        }

        private async void LoadResponsaveisFromDatabase()
        {
            try
            {
                using var context = new CursilhoDbContext();
                
                var responsaveis = await context.Responsaveis
                    .Include(r => r.Cursilho)
                    .Include(r => r.Cidade)
                    .Include(r => r.Mensagem)
                    .Include(r => r.Grupo)
                    .OrderBy(r => r.Nome)
                    .ToListAsync();

                Responsaveis.Clear();
                foreach (var responsavel in responsaveis)
                {
                    Responsaveis.Add(responsavel);
                }

                OnPropertyChanged(nameof(ResponsaveisFiltrados));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar responsáveis: {ex.Message}");
            }
        }

        private async Task SaveResponsavelToDatabaseAsync(Responsavel responsavel)
        {
            try
            {
                using var context = new CursilhoDbContext();
                
                // Validações antes de salvar
                System.Diagnostics.Debug.WriteLine($"Validando responsável antes de salvar...");
                System.Diagnostics.Debug.WriteLine($"Nome: {responsavel.Nome}");
                System.Diagnostics.Debug.WriteLine($"CursilhoId: {responsavel.CursilhoId}");
                System.Diagnostics.Debug.WriteLine($"CidadeId: {responsavel.CidadeId}");
                
                // Verifica se o Nome está preenchido (obrigatório)
                if (string.IsNullOrWhiteSpace(responsavel.Nome))
                {
                    System.Diagnostics.Debug.WriteLine("Erro: Nome é obrigatório");
                    return;
                }
                
                // Verifica se CursilhoId existe
                var cursilhoExists = await context.Cursilhos.AnyAsync(c => c.CursilhoId == responsavel.CursilhoId);
                if (!cursilhoExists)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro: CursilhoId {responsavel.CursilhoId} não existe na tabela Cursilhos");
                    return;
                }
                
                // Verifica se CidadeId existe
                var cidadeExists = await context.Cidades.AnyAsync(c => c.CidadeId == responsavel.CidadeId);
                if (!cidadeExists)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro: CidadeId {responsavel.CidadeId} não existe na tabela Cidades");
                    return;
                }
                
                System.Diagnostics.Debug.WriteLine("Validações passaram, salvando...");
                
                // Limpa relacionamentos para evitar problemas de tracking
                var responsavelToSave = new Responsavel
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
                
                if (responsavelToSave.Id == 0)
                {
                    // Novo responsável
                    context.Responsaveis.Add(responsavelToSave);
                    System.Diagnostics.Debug.WriteLine($"Salvando novo responsável: {responsavelToSave.Nome}, CidadeId: {responsavelToSave.CidadeId}, CursilhoId: {responsavelToSave.CursilhoId}");
                }
                else
                {
                    // Responsável existente
                    context.Responsaveis.Update(responsavelToSave);
                    System.Diagnostics.Debug.WriteLine($"Atualizando responsável: {responsavelToSave.Nome}, Id: {responsavelToSave.Id}");
                }

                await context.SaveChangesAsync();
                System.Diagnostics.Debug.WriteLine($"Responsável salvo com sucesso no banco");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao salvar responsável: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private async Task DeleteResponsavelFromDatabaseAsync(int responsavelId)
        {
            try
            {
                using var context = new CursilhoDbContext();
                var responsavel = await context.Responsaveis.FindAsync(responsavelId);
                if (responsavel != null)
                {
                    context.Responsaveis.Remove(responsavel);
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao excluir responsável: {ex.Message}");
            }
        }
    }
}
