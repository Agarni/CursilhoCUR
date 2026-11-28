using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Messages;
using MCC_CUR_NET9.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using MCC_CUR_NET9.Converters;
using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Views.Dialogs;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.ViewModels;

public partial class CadastrosViewModel : ObservableObject
{
    private readonly AppConfig? appConfig;
    private readonly ICidadeService _cidadeService;
    private readonly ICandidatoService _candidatoService;
    private readonly IDialogService _dialogService;
    private readonly IGrupoService _grupoService;

    public ObservableCollection<Cidade> Cidades { get; set; } = new();
    public ObservableCollection<Candidato> Cursilhistas { get; set; } = new();
    public ObservableCollection<Candidato> CursilhistasFiltrados { get; set; } = new();
    public void AtualizarListagem() => AtualizarCursilhistasFiltrados();
    public ObservableCollection<Grupo> GruposDisponiveis { get; set; } = new();
    
    [ObservableProperty]
    private Cidade? cidadeSelecionada;

    public CadastrosViewModel() : this(null)
    {
    }

    partial void OnCidadeSelecionadaChanged(Cidade? value)
    {
        OnPropertyChanged(nameof(NomeCidadeSelecionada));
        MostrandoTodos = value == null;
        AtualizarCursilhistasFiltrados();
    }

    public string NomeCidadeSelecionada => CidadeSelecionada?.NomeCidade ?? string.Empty;
    public string NomeGrupoSelecionadoParaEdicao => GrupoSelecionadoParaEdicao?.Nome ?? string.Empty;
    
    [ObservableProperty]
    private Candidato? cursilhistaSelecionado;
    
    [ObservableProperty]
    private bool mostrandoTodos = true;
    
    [ObservableProperty]
    private string filtroTexto = string.Empty;

    partial void OnFiltroTextoChanged(string value)
    {
        AtualizarCursilhistasFiltrados();
    }

    partial void OnGrupoSelecionadoParaEdicaoChanged(Grupo? value)
    {
        OnPropertyChanged(nameof(NomeGrupoSelecionadoParaEdicao));
        if (CursilhistaParaEdicao == null)
        {
            return;
        }

        CursilhistaParaEdicao.GrupoId = value?.GrupoId ?? 0;
        CursilhistaParaEdicao.Grupo = value!;

        if (value != null)
        {
            Debug.WriteLine($"✓ Grupo selecionado para cursilhista: {value.Nome} ({value.GrupoId})");
        }
    }
    
    [ObservableProperty]
    private bool isPopupCidadeVisible = false;
    
    [ObservableProperty]
    private bool isPopupCursilhistaVisible = false;
    
    [ObservableProperty]
    private bool isVisualizandoCidade = false;
    
    [ObservableProperty]
    private bool isVisualizandoCursilhista = false;
    
    [ObservableProperty]
    private Cidade cidadeParaEdicao = new();
    
    [ObservableProperty]
    private Candidato cursilhistaParaEdicao = new();

    [ObservableProperty]
    private Grupo? grupoSelecionadoParaEdicao;
    
    [ObservableProperty]
    private string tituloPopupCidade = "Nova Cidade";
    
    [ObservableProperty]
    private string tituloPopupCursilhista = "Novo Cursilhista";
    
    [ObservableProperty]
    private bool isConfirmandoExclusaoCidade = false;
    
    [ObservableProperty]
    private Cidade? cidadeParaExcluir;
    
    [ObservableProperty]
    private bool isConfirmandoExclusaoCursilhista = false;
    
    [ObservableProperty]
    private Candidato? cursilhistaParaExcluir;
    
    public ObservableCollection<Responsavel> Responsaveis { get; set; } = new();
    
    [ObservableProperty]
    private string? mensagemErroExclusaoCidade;

    public Array SexoValues { get; }
    public Array EstadoCivilValues { get; } = EnumHelper.GetValues<EstadoCivil>();
    public Array NivelEscolaridadeValues { get; } = EnumHelper.GetValues<NivelEscolaridade>();

    private Cursilho? _cursilhoPadrao;
    public Cursilho? CursilhoPadrao
    {
        get => _cursilhoPadrao ?? appConfig?.CursilhoPadrao;
        set
        {
            _cursilhoPadrao = value;
            AtualizarCursilhistasFiltrados();
            OnPropertyChanged(nameof(CursilhoPadrao));
            OnPropertyChanged(nameof(GruposDoCursilhoAtual));
        }
    }

    public CadastrosViewModel(AppConfig? config = null)
    {
        appConfig = config;
        _cidadeService = ServiceLocator.GetService<ICidadeService>();
        _candidatoService = ServiceLocator.GetService<ICandidatoService>();
        _dialogService = ServiceLocator.GetService<IDialogService>();
        _grupoService = ServiceLocator.GetService<IGrupoService>();

        Cidades = _cidadeService.GetCidadesAtivas();
        _cidadeService.CidadeChanged += OnCidadeServiceChanged;
        
        // Carrega candidatos do banco via serviço
        Cursilhistas = _candidatoService.GetCandidatos();
        _candidatoService.CandidatoChanged += OnCandidatoServiceChanged;
        CarregarGruposDisponiveis();
        
        SexoValues = Enum.GetValues(typeof(Sexo));
        AtualizarCursilhistasFiltrados();
        
        // Registra para mensagens de mudança de cursilho
        WeakReferenceMessenger.Default.Register<CursilhoPadraoChangedMessage>(this, (r, m) =>
        {
            CursilhoPadrao = m.Value;
        });

        if (appConfig != null)
        {
            appConfig.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(appConfig.CursilhoPadrao))
                {
                    // Mantém a seleção local sincronizada e dispara todos os refreshes dependentes
                    CursilhoPadrao = appConfig.CursilhoPadrao;
                }
            };
        }
    }

    private async void OnCidadeServiceChanged(object? sender, CidadeChangedEventArgs e)
    {
        // Recarrega a lista de cidades do banco de dados
        await _cidadeService.RecarregarCidadesAsync();
        AtualizarCursilhistasFiltrados();
    }

    private void OnCandidatoServiceChanged(object? sender, CandidatoChangedEventArgs e)
    {
        // Recarrega a lista de candidatos quando há mudanças
        Cursilhistas = _candidatoService.GetCandidatos();
        CarregarGruposDisponiveis();
        AtualizarCursilhistasFiltrados();
    }

    [RelayCommand]
    private void MostrarTodos()
    {
        CidadeSelecionada = null;
        MostrandoTodos = true;
        AtualizarCursilhistasFiltrados();
        Debug.WriteLine("✓ Mostrando todos os cursilhistas");
    }

    [RelayCommand]
    private void NovaCidade()
    {
        CidadeParaEdicao = new Cidade { CidadeAtiva = true };
        TituloPopupCidade = "Nova Cidade";
        IsVisualizandoCidade = false;
        IsPopupCidadeVisible = true;
        Debug.WriteLine("✓ Abrindo formulário para nova cidade");
    }

    [RelayCommand]
    private void EditarCidade(Cidade? cidade)
    {
        if (cidade == null) return;
        CidadeParaEdicao = new Cidade
        {
            CidadeId = cidade.CidadeId,
            NomeCidade = cidade.NomeCidade,
            CidadeAtiva = cidade.CidadeAtiva
        };
        TituloPopupCidade = $"Editar Cidade - {cidade.NomeCidade}";
        IsVisualizandoCidade = false;
        IsPopupCidadeVisible = true;
        Debug.WriteLine($"✓ Editando cidade: {cidade.NomeCidade}");
        AtualizarCidadesOrdenadas();
    }

    [RelayCommand]
    private void VisualizarCidade(Cidade? cidade)
    {
        if (cidade == null) return;
        CidadeParaEdicao = cidade;
        TituloPopupCidade = $"Visualizar Cidade - {cidade.NomeCidade}";
        IsVisualizandoCidade = true;
        IsPopupCidadeVisible = true;
        Debug.WriteLine($"👁 Visualizando cidade: {cidade.NomeCidade}");
    }

    [RelayCommand]
    private void ExcluirCidade(Cidade? cidade)
    {
        if (cidade == null) return;
        Debug.WriteLine($"??? Solicitada exclusão da cidade: {cidade.NomeCidade}");
        Cidades.Remove(cidade);
        AtualizarCidadesOrdenadas();
        AtualizarCursilhistasFiltrados();
        Debug.WriteLine($"? Cidade {cidade.NomeCidade} removida");
    }

    [RelayCommand]
    private void NovoCursilhista()
    {
        var primeiraCidade = Cidades.FirstOrDefault();
        CarregarGruposDisponiveis();
        var primeiroGrupo = GruposDoCursilhoAtual.FirstOrDefault();

        if (primeiraCidade == null)
        {
            Debug.WriteLine("✗ Não há cidades disponíveis para criar cursilhista");
            return;
        }

        if (CursilhoPadrao == null)
        {
            Debug.WriteLine("✗ Não há cursilho padrão definido");
            return;
        }

        CursilhistaParaEdicao = new Candidato
        {
            SexoPessoa = Sexo.Masculino,
            EstadoCivil = EstadoCivil.Solteiro,
            Escolaridade = NivelEscolaridade.NaoInformado,
            DataNascimento = DateTime.Now.AddYears(-18),
            CandidatoCidade = primeiraCidade,
            CandidatoCidadeId = primeiraCidade.CidadeId,
            PadrinhoCidade = primeiraCidade,
            PadrinhoCidadeId = primeiraCidade.CidadeId,
            CursilhoId = CursilhoPadrao.CursilhoId,
            GrupoId = primeiroGrupo?.GrupoId ?? 0,
            Grupo = primeiroGrupo!
        };

        GrupoSelecionadoParaEdicao = primeiroGrupo;

        TituloPopupCursilhista = "Novo Cursilhista";
        IsVisualizandoCursilhista = false;
        IsPopupCursilhistaVisible = true;
    }

    [RelayCommand]
    private void EditarCursilhista(Candidato? cursilhista)
    {
        if (cursilhista == null) return;
        CarregarGruposDisponiveis();
        CursilhistaParaEdicao = cursilhista.Clone();
        GrupoSelecionadoParaEdicao = GruposDoCursilhoAtual
            .FirstOrDefault(g => g.GrupoId == CursilhistaParaEdicao.GrupoId);
        TituloPopupCursilhista = $"Editar Cursilhista - {cursilhista.Nome}";
        IsVisualizandoCursilhista = false;
        IsPopupCursilhistaVisible = true;
        Debug.WriteLine($"✓ Editando cursilhista: {cursilhista.Nome}");
    }

    [RelayCommand]
    private void VisualizarCursilhista(Candidato? cursilhista)
    {
        if (cursilhista == null) return;
        CarregarGruposDisponiveis();
        CursilhistaParaEdicao = cursilhista;
        GrupoSelecionadoParaEdicao = GruposDoCursilhoAtual
            .FirstOrDefault(g => g.GrupoId == CursilhistaParaEdicao.GrupoId);
        TituloPopupCursilhista = $"Visualizar Cursilhista - {cursilhista.Nome}";
        IsVisualizandoCursilhista = true;
        IsPopupCursilhistaVisible = true;
        Debug.WriteLine($"👁 Visualizando cursilhista: {cursilhista.Nome}");
    }

    [RelayCommand]
    private async Task ExcluirCursilhistaAsync(Candidato? cursilhista)
    {
        await SolicitarExclusaoCursilhistaAsync(cursilhista);
    }

    [RelayCommand]
    private async Task SalvarCidade()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(CidadeParaEdicao.NomeCidade))
            {
                Debug.WriteLine("✗ Nome da cidade é obrigatório");
                return;
            }
            
            bool sucesso;
            if (CidadeParaEdicao.CidadeId == 0)
            {
                // Nova cidade
                sucesso = await _cidadeService.AdicionarCidadeAsync(CidadeParaEdicao);
                Debug.WriteLine(sucesso ? $"✓ Nova cidade salva: {CidadeParaEdicao.NomeCidade}" : "✗ Erro ao salvar nova cidade");
            }
            else
            {
                // Cidade existente
                sucesso = await _cidadeService.AtualizarCidadeAsync(CidadeParaEdicao);
                Debug.WriteLine(sucesso ? $"✓ Cidade atualizada: {CidadeParaEdicao.NomeCidade}" : "✗ Erro ao atualizar cidade");
            }
            
            if (sucesso)
            {
                // Atualiza lista local
                Cidades = _cidadeService.GetCidadesAtivas();
                AtualizarCursilhistasFiltrados();
                IsPopupCidadeVisible = false;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"✗ Erro ao salvar cidade: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task SalvarCursilhista()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(CursilhistaParaEdicao.Nome))
            {
                Debug.WriteLine("✗ Nome do cursilhista é obrigatório");
                return;
            }

            // Configura o CursilhoId se necessário
            if (CursilhoPadrao != null)
            {
                CursilhistaParaEdicao.CursilhoId = CursilhoPadrao.CursilhoId;
            }

            CursilhistaParaEdicao.GrupoId = GrupoSelecionadoParaEdicao?.GrupoId ?? 0;
            CursilhistaParaEdicao.Grupo = GrupoSelecionadoParaEdicao!;

            // Garante que os IDs das cidades estão corretos
            if (CursilhistaParaEdicao.CandidatoCidade != null)
            {
                CursilhistaParaEdicao.CandidatoCidadeId = CursilhistaParaEdicao.CandidatoCidade.CidadeId;
            }
            if (CursilhistaParaEdicao.PadrinhoCidade != null)
            {
                CursilhistaParaEdicao.PadrinhoCidadeId = CursilhistaParaEdicao.PadrinhoCidade.CidadeId;
            }

            // Validações básicas antes de enviar
            if (CursilhistaParaEdicao.CandidatoCidadeId <= 0)
            {
                Debug.WriteLine("✗ Cidade do candidato é obrigatória");
                return;
            }
            
            if (CursilhistaParaEdicao.PadrinhoCidadeId <= 0)
            {
                Debug.WriteLine("✗ Cidade do padrinho é obrigatória");
                return;
            }
            
            if (CursilhistaParaEdicao.CursilhoId <= 0)
            {
                Debug.WriteLine("✗ Cursilho é obrigatório");
                return;
            }

            if (CursilhistaParaEdicao.GrupoId <= 0)
            {
                Debug.WriteLine("✗ Grupo é obrigatório");
                return;
            }

            Debug.WriteLine($"🔍 Salvando cursilhista: {CursilhistaParaEdicao.Nome}");
            Debug.WriteLine($"🔍 CandidatoCidadeId: {CursilhistaParaEdicao.CandidatoCidadeId}");
            Debug.WriteLine($"🔍 PadrinhoCidadeId: {CursilhistaParaEdicao.PadrinhoCidadeId}");
            Debug.WriteLine($"🔍 CursilhoId: {CursilhistaParaEdicao.CursilhoId}");

            bool sucesso;
            if (CursilhistaParaEdicao.Id == 0)
            {
                // Novo cursilhista
                sucesso = await _candidatoService.AdicionarCandidatoAsync(CursilhistaParaEdicao);
                Debug.WriteLine(sucesso ? $"✓ Novo cursilhista salvo: {CursilhistaParaEdicao.Nome}" : "✗ Erro ao salvar novo cursilhista");
            }
            else
            {
                // Cursilhista existente
                sucesso = await _candidatoService.AtualizarCandidatoAsync(CursilhistaParaEdicao);
                Debug.WriteLine(sucesso ? $"✓ Cursilhista atualizado: {CursilhistaParaEdicao.Nome}" : "✗ Erro ao atualizar cursilhista");
            }

            if (sucesso)
            {
                // Recarrega a lista do banco de dados
                Cursilhistas = _candidatoService.GetCandidatos();
                AtualizarCursilhistasFiltrados();
                IsPopupCursilhistaVisible = false;
                GrupoSelecionadoParaEdicao = null;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"✗ Erro ao salvar cursilhista: {ex.Message}");
        }
    }

    [RelayCommand]
    private void FecharPopupCidade()
    {
        IsPopupCidadeVisible = false;
        Debug.WriteLine("? Popup de cidade fechado");
    }

    [RelayCommand]
    private void FecharPopupCursilhista()
    {
        IsPopupCursilhistaVisible = false;
        GrupoSelecionadoParaEdicao = null;
        Debug.WriteLine("? Popup de cursilhista fechado");
    }

    private void CarregarGruposDisponiveis()
    {
        try
        {
            var grupos = _grupoService.GetAllGrupos();

            GruposDisponiveis.Clear();
            foreach (var grupo in grupos)
                GruposDisponiveis.Add(grupo);

            OnPropertyChanged(nameof(GruposDoCursilhoAtual));
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"✗ Erro ao carregar grupos: {ex.Message}");
        }
    }

    public IEnumerable<Grupo> GruposDoCursilhoAtual
    {
        get
        {
            if (CursilhoPadrao == null)
            {
                return Enumerable.Empty<Grupo>();
            }

            return GruposDisponiveis.Where(g => g.CursilhoId == CursilhoPadrao.CursilhoId);
        }
    }

    private void FiltrarCursilhistasPorCidade(Cidade cidade)
    {
        if (CursilhoPadrao == null)
        {
            CursilhistasFiltrados.Clear();
            Debug.WriteLine("?? Nenhum cursilho padrão definido; lista de cursilhistas limpa");
            return;
        }

        var filtrados = Cursilhistas
            .Where(c => c.CandidatoCidade?.CidadeId == cidade.CidadeId)
            .Where(c => c.CursilhoId == CursilhoPadrao.CursilhoId)
            .ToList();
        if (!string.IsNullOrWhiteSpace(FiltroTexto))
        {
            filtrados = filtrados
                .Where(c => c.Nome.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) ||
                            c.Telefones?.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) == true)
                .ToList();
        }
        CursilhistasFiltrados.Clear();
        foreach (var cursilhista in filtrados)
        {
            CursilhistasFiltrados.Add(cursilhista);
        }
        Debug.WriteLine($"?? Filtrados {CursilhistasFiltrados.Count} cursilhistas para {cidade.NomeCidade}");
    }

    private void AtualizarCursilhistasFiltrados()
    {
        if (CursilhoPadrao == null)
        {
            CursilhistasFiltrados.Clear();
            Debug.WriteLine("?? Nenhum cursilho padrão definido; lista de cursilhistas limpa");
            return;
        }

        IEnumerable<Candidato> query = Cursilhistas;
        if (CidadeSelecionada != null && !MostrandoTodos)
        {
            query = query.Where(c => c.CandidatoCidade?.CidadeId == CidadeSelecionada.CidadeId);
        }
        query = query.Where(c => c.CursilhoId == CursilhoPadrao.CursilhoId);
        if (!string.IsNullOrWhiteSpace(FiltroTexto))
        {
            query = query.Where(c => c.Nome.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) ||
                                     c.Telefones?.Contains(FiltroTexto, StringComparison.OrdinalIgnoreCase) == true);
        }
        var resultado = query.OrderBy(c => c.Nome).ToList();
        CursilhistasFiltrados.Clear();
        foreach (var cursilhista in resultado)
        {
            CursilhistasFiltrados.Add(cursilhista);
        }
        Debug.WriteLine($"?? {CursilhistasFiltrados.Count} cursilhistas filtrados");
    }

    private void AtualizarCidadesOrdenadas()
    {
        var ordenadas = Cidades.OrderBy(c => c.NomeCidade).ToList();
        Cidades.Clear();
        foreach (var cidade in ordenadas)
            Cidades.Add(cidade);
    }

    [RelayCommand]
    private void SelecionarCursilhista(Candidato? cursilhista)
    {
        if (cursilhista == null) return;
        CursilhistaSelecionado = cursilhista;
        Debug.WriteLine($"?? Cursilhista selecionado: {cursilhista.Nome}");
    }

    [RelayCommand]
    private void SelecionarCidade(Cidade? cidade)
    {
        if (cidade == null) return;
        CidadeSelecionada = cidade;
        Debug.WriteLine($"??? Cidade selecionada: {cidade.NomeCidade}");
    }

    [RelayCommand]
    private async Task SolicitarExclusaoCidadeAsync(Cidade? cidade)
    {
        if (cidade == null) return;
        
        // Verifica se a cidade tem cursilhistas ou responsáveis associados
        bool temCursilhista = Cursilhistas.Any(c => c.CandidatoCidade?.CidadeId == cidade.CidadeId);
        bool temResponsavel = Responsaveis.Any(r => r.CidadeId == cidade.CidadeId);
        
        if (temCursilhista || temResponsavel)
        {
            await _dialogService.ShowMessageDialogAsync(
                "Exclusão bloqueada",
                "Não é possível excluir esta cidade pois possui cursilhistas ou responsáveis associados.");
            Debug.WriteLine($"✗ Não é possível excluir a cidade {cidade.NomeCidade} - possui dependências");
            return;
        }
        
        var result = await _dialogService.ShowConfirmDialogAsync(
            "Confirma exclusão?",
            $"Deseja realmente excluir a cidade \"{cidade.NomeCidade}\"?");
        
        if (result)
        {
            CidadeParaExcluir = cidade;
            await ConfirmarExclusaoCidade();
        }
    }

    [RelayCommand]
    private async Task ConfirmarExclusaoCidade()
    {
        if (CidadeParaExcluir == null) return;
        
        try
        {
            bool sucesso = await _cidadeService.RemoverCidadeAsync(CidadeParaExcluir.CidadeId);
            
            if (sucesso)
            {
                // Atualiza lista local
                Cidades = _cidadeService.GetCidadesAtivas();
                AtualizarCursilhistasFiltrados();
                Debug.WriteLine($"✓ Cidade {CidadeParaExcluir.NomeCidade} excluída com sucesso");
            }
            else
            {
                Debug.WriteLine($"✗ Erro ao excluir a cidade {CidadeParaExcluir.NomeCidade}");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"✗ Erro ao excluir cidade: {ex.Message}");
        }
        finally
        {
            CidadeParaExcluir = null;
        }
    }

    [RelayCommand]
    private async Task SolicitarExclusaoCursilhistaAsync(Candidato? cursilhista)
    {
        if (cursilhista == null) return;
        
        var result = await _dialogService.ShowConfirmDialogAsync(
            "Confirma exclusão?",
            $"Deseja realmente excluir o cursilhista \"{cursilhista.Nome}\"?");
        
        if (result)
        {
            CursilhistaParaExcluir = cursilhista;
            await ConfirmarExclusaoCursilhista();
        }
    }

    [RelayCommand]
    private async Task ConfirmarExclusaoCursilhista()
    {
        if (CursilhistaParaExcluir == null) return;
        
        try
        {
            bool sucesso = await _candidatoService.RemoverCandidatoAsync(CursilhistaParaExcluir.Id);
            
            if (sucesso)
            {
                // Recarrega a lista do banco de dados
                Cursilhistas = _candidatoService.GetCandidatos();
                AtualizarCursilhistasFiltrados();
                Debug.WriteLine($"✓ Cursilhista {CursilhistaParaExcluir.Nome} excluído com sucesso");
            }
            else
            {
                Debug.WriteLine($"✗ Erro ao excluir o cursilhista {CursilhistaParaExcluir.Nome}");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"✗ Erro ao excluir cursilhista: {ex.Message}");
        }
        finally
        {
            CursilhistaParaExcluir = null;
        }
    }
}
