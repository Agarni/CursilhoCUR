using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using MCC_CUR_NET9.Converters;

namespace MCC_CUR_NET9.ViewModels;

public partial class CadastrosViewModel : ObservableObject
{
    private readonly AppConfig? appConfig;
    private readonly ICidadeService _cidadeService;

    public ObservableCollection<Cidade> Cidades { get; set; } = new();
    public ObservableCollection<Candidato> Cursilhistas { get; set; } = new();
    public ObservableCollection<Candidato> CursilhistasFiltrados { get; set; } = new();
    public Cidade? CidadeSelecionada { get; set; }
    public Candidato? CursilhistaSelecionado { get; set; }
    public bool MostrandoTodos { get; set; } = true;
    public string FiltroTexto { get; set; } = string.Empty;
    public bool IsPopupCidadeVisible { get; set; } = false;
    public bool IsPopupCursilhistaVisible { get; set; } = false;
    public bool IsVisualizandoCidade { get; set; } = false;
    public bool IsVisualizandoCursilhista { get; set; } = false;
    public Cidade CidadeParaEdicao { get; set; } = new();
    public Candidato CursilhistaParaEdicao { get; set; } = new();
    public DateTimeOffset DataNascimentoParaEdicao { get; set; } = DateTimeOffset.Now;
    public string TituloPopupCidade { get; set; } = "Nova Cidade";
    public string TituloPopupCursilhista { get; set; } = "Novo Cursilhista";
    public bool IsConfirmandoExclusaoCidade { get; set; } = false;
    public Cidade? CidadeParaExcluir { get; set; }
    public bool IsConfirmandoExclusaoCursilhista { get; set; } = false;
    public Candidato? CursilhistaParaExcluir { get; set; }
    public ObservableCollection<Responsavel> Responsaveis { get; set; } = new();
    public string? MensagemErroExclusaoCidade { get; set; }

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
        }
    }

    public CadastrosViewModel(AppConfig? config = null)
    {
        appConfig = config;
        _cidadeService = ServiceLocator.GetService<ICidadeService>();
        Cidades = _cidadeService.GetCidadesAtivas();
        _cidadeService.CidadeChanged += OnCidadeServiceChanged;
        SexoValues = Enum.GetValues(typeof(Sexo));
        CarregarDadosExemplo();
        AtualizarCursilhistasFiltrados();
        if (appConfig != null)
        {
            appConfig.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(appConfig.CursilhoPadrao))
                {
                    OnPropertyChanged(nameof(CursilhoPadrao));
                    AtualizarCursilhistasFiltrados();
                }
            };
        }
    }

    private void OnCidadeServiceChanged(object? sender, CidadeChangedEventArgs e)
    {
        Cidades = _cidadeService.GetCidadesAtivas();
    }

    [RelayCommand]
    private void MostrarTodos()
    {
        CidadeSelecionada = null;
        MostrandoTodos = true;
        AtualizarCursilhistasFiltrados();
        Debug.WriteLine("? Mostrando todos os cursilhistas");
    }

    [RelayCommand]
    private void NovaCidade()
    {
        CidadeParaEdicao = new Cidade { CidadeAtiva = true };
        TituloPopupCidade = "Nova Cidade";
        IsVisualizandoCidade = false;
        IsPopupCidadeVisible = true;
        Debug.WriteLine("? Abrindo formulário para nova cidade");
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
        Debug.WriteLine($"?? Editando cidade: {cidade.NomeCidade}");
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
        Debug.WriteLine($"??? Visualizando cidade: {cidade.NomeCidade}");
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
        CursilhistaParaEdicao = new Candidato
        {
            SexoPessoa = Sexo.Masculino,
            EstadoCivil = EstadoCivil.Solteiro,
            Escolaridade = NivelEscolaridade.NaoInformado,
            DataNascimento = DateTime.Now.AddYears(-18),
            CandidatoCidade = Cidades.FirstOrDefault() ?? new Cidade(),
            PadrinhoCidade = Cidades.FirstOrDefault() ?? new Cidade(),
            CursilhoId = CursilhoPadrao?.CursilhoId ?? 0
        };
        DataNascimentoParaEdicao = new DateTimeOffset(CursilhistaParaEdicao.DataNascimento);
        TituloPopupCursilhista = "Novo Cursilhista";
        IsVisualizandoCursilhista = false;
        IsPopupCursilhistaVisible = true;
        Debug.WriteLine("? Abrindo formulário para novo cursilhista");
    }

    [RelayCommand]
    private void EditarCursilhista(Candidato? cursilhista)
    {
        if (cursilhista == null) return;
        CursilhistaParaEdicao = cursilhista.Clone();
        DataNascimentoParaEdicao = new DateTimeOffset(CursilhistaParaEdicao.DataNascimento);
        TituloPopupCursilhista = $"Editar Cursilhista - {cursilhista.Nome}";
        IsVisualizandoCursilhista = false;
        IsPopupCursilhistaVisible = true;
        Debug.WriteLine($"?? Editando cursilhista: {cursilhista.Nome}");
    }

    [RelayCommand]
    private void VisualizarCursilhista(Candidato? cursilhista)
    {
        if (cursilhista == null) return;
        CursilhistaParaEdicao = cursilhista;
        TituloPopupCursilhista = $"Visualizar Cursilhista - {cursilhista.Nome}";
        IsVisualizandoCursilhista = true;
        IsPopupCursilhistaVisible = true;
        Debug.WriteLine($"??? Visualizando cursilhista: {cursilhista.Nome}");
    }

    [RelayCommand]
    private void ExcluirCursilhista(Candidato? cursilhista)
    {
        if (cursilhista == null) return;
        Debug.WriteLine($"??? Solicitada exclusão do cursilhista: {cursilhista.Nome}");
        Cursilhistas.Remove(cursilhista);
        AtualizarCursilhistasFiltrados();
        Debug.WriteLine($"? Cursilhista {cursilhista.Nome} removido");
    }

    [RelayCommand]
    private void SalvarCidade()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(CidadeParaEdicao.NomeCidade))
            {
                Debug.WriteLine("? Nome da cidade é obrigatório");
                return;
            }
            if (CidadeParaEdicao.CidadeId == 0)
            {
                CidadeParaEdicao.CidadeId = Cidades.Count > 0 ? Cidades.Max(c => c.CidadeId) + 1 : 1;
                Cidades.Add(CidadeParaEdicao);
                Debug.WriteLine($"? Nova cidade salva: {CidadeParaEdicao.NomeCidade}");
            }
            else
            {
                var cidadeExistente = Cidades.FirstOrDefault(c => c.CidadeId == CidadeParaEdicao.CidadeId);
                if (cidadeExistente != null)
                {
                    cidadeExistente.NomeCidade = CidadeParaEdicao.NomeCidade;
                    cidadeExistente.CidadeAtiva = CidadeParaEdicao.CidadeAtiva;
                    Debug.WriteLine($"? Cidade atualizada: {CidadeParaEdicao.NomeCidade}");
                }
            }
            AtualizarCidadesOrdenadas();
            AtualizarCursilhistasFiltrados();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? Erro ao salvar cidade: {ex.Message}");
        }
    }

    [RelayCommand]
    private void SalvarCursilhista()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(CursilhistaParaEdicao.Nome))
            {
                Debug.WriteLine("? Nome do cursilhista é obrigatório");
                return;
            }
            if (CursilhistaParaEdicao.Id == 0)
            {
                CursilhistaParaEdicao.Id = Cursilhistas.Count > 0 ? Cursilhistas.Max(c => c.Id) + 1 : 1;
                Cursilhistas.Add(CursilhistaParaEdicao);
                Debug.WriteLine($"? Novo cursilhista salvo: {CursilhistaParaEdicao.Nome}");
            }
            else
            {
                var cursilhistaExistente = Cursilhistas.FirstOrDefault(c => c.Id == CursilhistaParaEdicao.Id);
                if (cursilhistaExistente is not null)
                {
                    cursilhistaExistente.Nome = CursilhistaParaEdicao.Nome;
                    cursilhistaExistente.NomeCracha = CursilhistaParaEdicao.NomeCracha;
                    cursilhistaExistente.DataNascimento = DataNascimentoParaEdicao.DateTime;
                    cursilhistaExistente.SexoPessoa = CursilhistaParaEdicao.SexoPessoa;
                    cursilhistaExistente.Email = CursilhistaParaEdicao.Email;
                    cursilhistaExistente.Telefones = CursilhistaParaEdicao.Telefones;
                    cursilhistaExistente.EstadoCivil = CursilhistaParaEdicao.EstadoCivil;
                    cursilhistaExistente.Profissao = CursilhistaParaEdicao.Profissao;
                    cursilhistaExistente.Escolaridade = CursilhistaParaEdicao.Escolaridade;
                    cursilhistaExistente.Paroquia = CursilhistaParaEdicao.Paroquia;
                    cursilhistaExistente.PastoralQueParticipa = CursilhistaParaEdicao.PastoralQueParticipa;
                    cursilhistaExistente.RestricaoAlimentar = CursilhistaParaEdicao.RestricaoAlimentar;
                    cursilhistaExistente.NomePadrinho = CursilhistaParaEdicao.NomePadrinho;
                    cursilhistaExistente.CURPadrinho = CursilhistaParaEdicao.CURPadrinho;
                    cursilhistaExistente.PadrinhoTelefones = CursilhistaParaEdicao.PadrinhoTelefones;
                    cursilhistaExistente.PadrinhoParoquia = CursilhistaParaEdicao.PadrinhoParoquia;
                    cursilhistaExistente.CandidatoCidade = CursilhistaParaEdicao.CandidatoCidade;
                    cursilhistaExistente.PadrinhoCidade = CursilhistaParaEdicao.PadrinhoCidade;
                    cursilhistaExistente.SacramentoBatismo = CursilhistaParaEdicao.SacramentoBatismo;
                    cursilhistaExistente.SacramentoEucaristia = CursilhistaParaEdicao.SacramentoEucaristia;
                    cursilhistaExistente.SacramentoCrisma = CursilhistaParaEdicao.SacramentoCrisma;
                    cursilhistaExistente.SacramentoOrdemMatrimonio = CursilhistaParaEdicao.SacramentoOrdemMatrimonio;
                    cursilhistaExistente.Observacoes = CursilhistaParaEdicao.Observacoes;
                }
            }
            IsPopupCursilhistaVisible = false;
            AtualizarCursilhistasFiltrados();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? Erro ao salvar cursilhista: {ex.Message}");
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
        Debug.WriteLine("? Popup de cursilhista fechado");
    }

    private void FiltrarCursilhistasPorCidade(Cidade cidade)
    {
        var filtrados = Cursilhistas
            .Where(c => c.CandidatoCidade?.CidadeId == cidade.CidadeId)
            .Where(c => appConfig?.CursilhoPadrao == null || c.CursilhoId == appConfig.CursilhoPadrao.CursilhoId)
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
        IEnumerable<Candidato> query = Cursilhistas;
        if (CidadeSelecionada != null && !MostrandoTodos)
        {
            query = query.Where(c => c.CandidatoCidade?.CidadeId == CidadeSelecionada.CidadeId);
        }
        if (CursilhoPadrao != null)
        {
            query = query.Where(c => c.CursilhoId == CursilhoPadrao.CursilhoId);
        }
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

    private void CarregarDadosExemplo()
    {
        if (Cidades.Count > 5)
        {
            var candidatos = new List<(int id, string nome, string cracha, int cidadeIdx, string tel, string email, int padrinhoIdx, int anos, Sexo sexo)>
            {
                (1, "João Silva Santos", "João", 0, "(16) 99999-1111", "joao@email.com", 0, -30, Sexo.Masculino),
                (2, "Pedro Santos Oliveira", "Pedro", 1, "(16) 99999-2222", "pedro@email.com", 1, -35, Sexo.Masculino),
                (3, "Paulo Oliveira Costa", "Paulo", 0, "(16) 99999-3333", "paulo@email.com", 0, -28, Sexo.Masculino),
                (4, "Lucas Costa Silva", "Lucas", 1, "(16) 99999-4444", "lucas@email.com", 1, -32, Sexo.Masculino),
                (5, "Marcos Ferreira Lima", "Marcos", 2, "(16) 99999-5555", "marcos@email.com", 2, -29, Sexo.Masculino),
                (6, "André Rodrigues Alves", "André", 3, "(16) 99999-6666", "andre@email.com", 3, -33, Sexo.Masculino),
                (7, "Felipe Nascimento Pereira", "Felipe", 0, "(16) 99999-7777", "felipe@email.com", 0, -26, Sexo.Masculino),
                (8, "Rafael Martins Souza", "Rafael", 2, "(16) 99999-8888", "rafael@email.com", 2, -31, Sexo.Masculino),
                (9, "Carlos Ribeiro Santos", "Carlos", 4, "(16) 99999-9999", "carlos@email.com", 4, -27, Sexo.Masculino),
                (10, "Daniel Souza Lima", "Daniel", 5, "(16) 99999-0000", "daniel@email.com", 5, -34, Sexo.Masculino)
            };
            foreach (var c in candidatos)
            {
                if (c.cidadeIdx < Cidades.Count && c.padrinhoIdx < Cidades.Count)
                {
                    var candidato = new Candidato {
                        Id = c.id,
                        Nome = c.nome,
                        NomeCracha = c.cracha,
                        CandidatoCidade = Cidades[c.cidadeIdx],
                        Telefones = c.tel,
                        Email = c.email,
                        SexoPessoa = c.sexo,
                        DataNascimento = DateTime.Now.AddYears(c.anos),
                        PadrinhoCidade = Cidades[c.padrinhoIdx],
                        CursilhoId = CursilhoPadrao?.CursilhoId ?? 0
                    };
                    if (candidato.CandidatoCidade != null && candidato.PadrinhoCidade != null)
                        Cursilhistas.Add(candidato);
                }
            }
            Debug.WriteLine($"? Carregados {Cidades.Count} cidades e {Cursilhistas.Count} cursilhistas");
        }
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
    private void SolicitarExclusaoCidade(Cidade? cidade)
    {
        if (cidade == null) return;
        bool temCursilhista = Cursilhistas.Any(c => c.CandidatoCidade?.CidadeId == cidade.CidadeId);
        bool temResponsavel = Responsaveis.Any(r => r.CidadeId == cidade.CidadeId);
        // ... lógica de confirmação/exclusão ...
    }
}
