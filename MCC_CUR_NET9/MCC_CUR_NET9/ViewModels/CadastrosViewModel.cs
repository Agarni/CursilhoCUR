using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;
using MCC_CUR_NET9.Converters;

namespace MCC_CUR_NET9.ViewModels;

public partial class CadastrosViewModel : ObservableObject
{
    [ObservableProperty] private ObservableCollection<Cidade> cidades = new();

    [ObservableProperty] private ObservableCollection<Candidato> cursilhistas = new();

    [ObservableProperty] private ObservableCollection<Candidato> cursilhistasFiltrados = new();

    [ObservableProperty] private Cidade? cidadeSelecionada;

    [ObservableProperty] private Candidato? cursilhistaSelecionado;

    [ObservableProperty] private bool mostrandoTodos = true;

    [ObservableProperty] private string filtroTexto = string.Empty;

    [ObservableProperty] private bool isPopupCidadeVisible = false;

    [ObservableProperty] private bool isPopupCursilhistaVisible = false;

    [ObservableProperty] private bool isVisualizandoCidade = false;

    [ObservableProperty] private bool isVisualizandoCursilhista = false;

    [ObservableProperty] private Cidade cidadeParaEdicao = new();

    [ObservableProperty] private Candidato cursilhistaParaEdicao = new();

    [ObservableProperty] private string tituloPopupCidade = "Nova Cidade";

    [ObservableProperty] private string tituloPopupCursilhista = "Novo Cursilhista";

    [ObservableProperty] private bool isConfirmandoExclusaoCidade = false;
    [ObservableProperty] private Cidade? cidadeParaExcluir;
    [ObservableProperty] private bool isConfirmandoExclusaoCursilhista = false;
    [ObservableProperty] private Candidato? cursilhistaParaExcluir;

    [ObservableProperty] private ObservableCollection<Responsavel> responsaveis = new();
    [ObservableProperty] private string? mensagemErroExclusaoCidade;

    // Propriedades para enums
    public List<EnumValueDescription> SexoValues { get; } = EnumHelper.GetEnumValues<Sexo>();
    public List<EnumValueDescription> EstadoCivilValues { get; } = EnumHelper.GetEnumValues<EstadoCivil>();
    public List<EnumValueDescription> NivelEscolaridadeValues { get; } = EnumHelper.GetEnumValues<NivelEscolaridade>();

    // Propriedades auxiliares para seleção de enum
    public EnumValueDescription? SexoSelecionado
    {
        get => SexoValues.FirstOrDefault(x => x.Value != null && x.Value.Equals(CursilhistaParaEdicao.SexoPessoa));
        set
        {
            if (value?.Value is Sexo sexo)
            {
                CursilhistaParaEdicao.SexoPessoa = sexo;
                OnPropertyChanged();
            }
        }
    }

    public EnumValueDescription? EstadoCivilSelecionado
    {
        get => EstadoCivilValues.FirstOrDefault(x => x.Value != null && x.Value.Equals(CursilhistaParaEdicao.EstadoCivil));
        set
        {
            if (value?.Value is EstadoCivil estadoCivil)
            {
                CursilhistaParaEdicao.EstadoCivil = estadoCivil;
                OnPropertyChanged();
            }
        }
    }

    public EnumValueDescription? EscolaridadeSelecionada
    {
        get => NivelEscolaridadeValues.FirstOrDefault(x => x.Value != null && x.Value.Equals(CursilhistaParaEdicao.Escolaridade));
        set
        {
            if (value?.Value is NivelEscolaridade escolaridade)
            {
                CursilhistaParaEdicao.Escolaridade = escolaridade;
                OnPropertyChanged();
            }
        }
    }

    public CadastrosViewModel()
    {
        CarregarDadosExemplo();
        AtualizarCursilhistasFiltrados();
    }

    partial void OnCidadeSelecionadaChanged(Cidade? value)
    {
        if (value != null)
        {
            MostrandoTodos = false;
            FiltrarCursilhistasPorCidade(value);
            Debug.WriteLine($"? Cidade selecionada: {value.NomeCidade}");
        }
    }

    partial void OnFiltroTextoChanged(string value)
    {
        AtualizarCursilhistasFiltrados();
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
        CidadeParaEdicao = new Cidade { CidadeAtiva = 1 };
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
        // Garante que a lista está ordenada após editar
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
    private async Task ExcluirCidadeAsync(Cidade? cidade)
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
            PadrinhoCidade = Cidades.FirstOrDefault() ?? new Cidade()
        };
        TituloPopupCursilhista = "Novo Cursilhista";
        IsVisualizandoCursilhista = false;
        IsPopupCursilhistaVisible = true;
        Debug.WriteLine("? Abrindo formulário para novo cursilhista");
    }

    [RelayCommand]
    private void EditarCursilhista(Candidato? cursilhista)
    {
        if (cursilhista == null) return;

        // Clonar objeto para edição
        CursilhistaParaEdicao = new Candidato
        {
            Id = cursilhista.Id,
            Nome = cursilhista.Nome,
            NomeCracha = cursilhista.NomeCracha,
            DataNascimento = cursilhista.DataNascimento,
            SexoPessoa = cursilhista.SexoPessoa,
            Email = cursilhista.Email,
            Telefones = cursilhista.Telefones,
            EstadoCivil = cursilhista.EstadoCivil,
            Profissao = cursilhista.Profissao,
            Escolaridade = cursilhista.Escolaridade,
            Paroquia = cursilhista.Paroquia,
            RestricaoAlimentar = cursilhista.RestricaoAlimentar,
            NomePadrinho = cursilhista.NomePadrinho,
            CURPadrinho = cursilhista.CURPadrinho,
            PadrinhoTelefones = cursilhista.PadrinhoTelefones,
            PadrinhoParoquia = cursilhista.PadrinhoParoquia,
            CandidatoCidade = cursilhista.CandidatoCidade,
            PadrinhoCidade = cursilhista.PadrinhoCidade
        };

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
    private async Task ExcluirCursilhistaAsync(Candidato? cursilhista)
    {
        if (cursilhista == null) return;

        Debug.WriteLine($"??? Solicitada exclusão do cursilhista: {cursilhista.Nome}");

        // Simular exclus�o
        Cursilhistas.Remove(cursilhista);
        AtualizarCursilhistasFiltrados();

        Debug.WriteLine($"? Cursilhista {cursilhista.Nome} removido");
    }

    [RelayCommand]
    private async Task SalvarCidadeAsync()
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
            IsPopupCidadeVisible = false;
            AtualizarCursilhistasFiltrados();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"? Erro ao salvar cidade: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task SalvarCursilhistaAsync()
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
                // Novo cursilhista
                CursilhistaParaEdicao.Id = Cursilhistas.Count > 0 ? Cursilhistas.Max(c => c.Id) + 1 : 1;
                Cursilhistas.Add(CursilhistaParaEdicao);
                Debug.WriteLine($"? Novo cursilhista salvo: {CursilhistaParaEdicao.Nome}");
            }
            else
            {
                // Editar cursilhista existente
                var cursilhistaExistente = Cursilhistas.FirstOrDefault(c => c.Id == CursilhistaParaEdicao.Id);
                if (cursilhistaExistente != null)
                {
                    // Atualizar propriedades
                    cursilhistaExistente.Nome = CursilhistaParaEdicao.Nome;
                    cursilhistaExistente.NomeCracha = CursilhistaParaEdicao.NomeCracha;
                    cursilhistaExistente.DataNascimento = CursilhistaParaEdicao.DataNascimento;
                    cursilhistaExistente.SexoPessoa = CursilhistaParaEdicao.SexoPessoa;
                    cursilhistaExistente.Email = CursilhistaParaEdicao.Email;
                    cursilhistaExistente.Telefones = CursilhistaParaEdicao.Telefones;
                    cursilhistaExistente.EstadoCivil = CursilhistaParaEdicao.EstadoCivil;
                    cursilhistaExistente.Profissao = CursilhistaParaEdicao.Profissao;
                    cursilhistaExistente.Escolaridade = CursilhistaParaEdicao.Escolaridade;
                    cursilhistaExistente.Paroquia = CursilhistaParaEdicao.Paroquia;
                    cursilhistaExistente.RestricaoAlimentar = CursilhistaParaEdicao.RestricaoAlimentar;
                    cursilhistaExistente.NomePadrinho = CursilhistaParaEdicao.NomePadrinho;
                    cursilhistaExistente.CURPadrinho = CursilhistaParaEdicao.CURPadrinho;
                    cursilhistaExistente.PadrinhoTelefones = CursilhistaParaEdicao.PadrinhoTelefones;
                    cursilhistaExistente.PadrinhoParoquia = CursilhistaParaEdicao.PadrinhoParoquia;
                    cursilhistaExistente.CandidatoCidade = CursilhistaParaEdicao.CandidatoCidade;
                    cursilhistaExistente.PadrinhoCidade = CursilhistaParaEdicao.PadrinhoCidade;

                    Debug.WriteLine($"? Cursilhista atualizado: {CursilhistaParaEdicao.Nome}");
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
        // Cidades de exemplo
        var cidades = new[]
        {
            new Cidade { CidadeId = 1, NomeCidade = "Jaboticabal", CidadeAtiva = 1 },
            new Cidade { CidadeId = 2, NomeCidade = "Monte Alto", CidadeAtiva = 1 },
            new Cidade { CidadeId = 3, NomeCidade = "Guariba", CidadeAtiva = 1 },
            new Cidade { CidadeId = 4, NomeCidade = "Pitangueiras", CidadeAtiva = 1 },
            new Cidade { CidadeId = 5, NomeCidade = "Taquaritinga", CidadeAtiva = 1 },
            new Cidade { CidadeId = 6, NomeCidade = "Matão", CidadeAtiva = 1 }
        };

        foreach (var cidade in cidades.OrderBy(c => c.NomeCidade))
        {
            Cidades.Add(cidade);
        }

        // Cursilhistas de exemplo
        var cursilhistas = new[]
        {
            new Candidato
            {
                Id = 1, Nome = "João Silva Santos", NomeCracha = "João", CandidatoCidade = cidades[0], Telefones = "(16) 99999-1111", Email = "joao@email.com",
                SexoPessoa = Sexo.Masculino, DataNascimento = DateTime.Now.AddYears(-30), PadrinhoCidade = cidades[0]
            },
            new Candidato
            {
                Id = 2, Nome = "Pedro Santos Oliveira", NomeCracha = "Pedro", CandidatoCidade = cidades[1], Telefones = "(16) 99999-2222", Email = "pedro@email.com",
                SexoPessoa = Sexo.Masculino, DataNascimento = DateTime.Now.AddYears(-35), PadrinhoCidade = cidades[1]
            },
            new Candidato
            {
                Id = 3, Nome = "Paulo Oliveira Costa", NomeCracha = "Paulo", CandidatoCidade = cidades[0], Telefones = "(16) 99999-3333", Email = "paulo@email.com",
                SexoPessoa = Sexo.Masculino, DataNascimento = DateTime.Now.AddYears(-28), PadrinhoCidade = cidades[0]
            },
            new Candidato
            {
                Id = 4, Nome = "Lucas Costa Silva", NomeCracha = "Lucas", CandidatoCidade = cidades[1], Telefones = "(16) 99999-4444", Email = "lucas@email.com",
                SexoPessoa = Sexo.Masculino, DataNascimento = DateTime.Now.AddYears(-32), PadrinhoCidade = cidades[1]
            },
            new Candidato
            {
                Id = 5, Nome = "Marcos Ferreira Lima", NomeCracha = "Marcos", CandidatoCidade = cidades[2], Telefones = "(16) 99999-5555", Email = "marcos@email.com",
                SexoPessoa = Sexo.Masculino, DataNascimento = DateTime.Now.AddYears(-29), PadrinhoCidade = cidades[2]
            },
            new Candidato
            {
                Id = 6, Nome = "André Rodrigues Alves", NomeCracha = "André", CandidatoCidade = cidades[3], Telefones = "(16) 99999-6666", Email = "andre@email.com",
                SexoPessoa = Sexo.Masculino, DataNascimento = DateTime.Now.AddYears(-33), PadrinhoCidade = cidades[3]
            },
            new Candidato
            {
                Id = 7, Nome = "Felipe Nascimento Pereira", NomeCracha = "Felipe", CandidatoCidade = cidades[0], Telefones = "(16) 99999-7777",
                Email = "felipe@email.com", SexoPessoa = Sexo.Masculino, DataNascimento = DateTime.Now.AddYears(-26), PadrinhoCidade = cidades[0]
            },
            new Candidato
            {
                Id = 8, Nome = "Rafael Martins Souza", NomeCracha = "Rafael", CandidatoCidade = cidades[2], Telefones = "(16) 99999-8888", Email = "rafael@email.com",
                SexoPessoa = Sexo.Masculino, DataNascimento = DateTime.Now.AddYears(-31), PadrinhoCidade = cidades[2]
            },
            new Candidato
            {
                Id = 9, Nome = "Carlos Ribeiro Santos", NomeCracha = "Carlos", CandidatoCidade = cidades[4], Telefones = "(16) 99999-9999", Email = "carlos@email.com",
                SexoPessoa = Sexo.Masculino, DataNascimento = DateTime.Now.AddYears(-27), PadrinhoCidade = cidades[4]
            },
            new Candidato
            {
                Id = 10, Nome = "Daniel Souza Lima", NomeCracha = "Daniel", CandidatoCidade = cidades[5], Telefones = "(16) 99999-0000", Email = "daniel@email.com",
                SexoPessoa = Sexo.Masculino, DataNascimento = DateTime.Now.AddYears(-34), PadrinhoCidade = cidades[5]
            }
        };

        foreach (var cursilhista in cursilhistas)
        {
            Cursilhistas.Add(cursilhista);
        }

        Debug.WriteLine($"? Carregados {Cidades.Count} cidades e {Cursilhistas.Count} cursilhistas");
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
        // Verifica dependências de cursilhistas
        bool temCursilhista = Cursilhistas.Any(c => c.CandidatoCidade?.CidadeId == cidade.CidadeId);
        // Verifica dependências de responsáveis
        bool temResponsavel = Responsaveis.Any(r => r.CidadeId == cidade.CidadeId);
        if (temCursilhista || temResponsavel)
        {
            MensagemErroExclusaoCidade = "Não é possível excluir a cidade, pois existem " +
                                         (temCursilhista ? "cursilhistas" : "") +
                                         (temCursilhista && temResponsavel ? " e " : "") +
                                         (temResponsavel ? "responsáveis" : "") +
                                         " vinculados a ela.";
            IsConfirmandoExclusaoCidade = false;
            CidadeParaExcluir = null;
            return;
        }
        MensagemErroExclusaoCidade = null;
        CidadeParaExcluir = cidade;
        IsConfirmandoExclusaoCidade = true;
    }

    [RelayCommand]
    private async Task ConfirmarExclusaoCidadeAsync()
    {
        if (CidadeParaExcluir != null)
        {
            await ExcluirCidadeAsync(CidadeParaExcluir);
        }

        IsConfirmandoExclusaoCidade = false;
        CidadeParaExcluir = null;
    }

    [RelayCommand]
    private void CancelarExclusaoCidade()
    {
        IsConfirmandoExclusaoCidade = false;
        CidadeParaExcluir = null;
    }

    [RelayCommand]
    private void SolicitarExclusaoCursilhista(Candidato? cursilhista)
    {
        if (cursilhista == null) return;
        CursilhistaParaExcluir = cursilhista;
        IsConfirmandoExclusaoCursilhista = true;
    }

    [RelayCommand]
    private async Task ConfirmarExclusaoCursilhistaAsync()
    {
        if (CursilhistaParaExcluir != null)
        {
            await ExcluirCursilhistaAsync(CursilhistaParaExcluir);
        }
        IsConfirmandoExclusaoCursilhista = false;
        CursilhistaParaExcluir = null;
    }

    [RelayCommand]
    private void CancelarExclusaoCursilhista()
    {
        IsConfirmandoExclusaoCursilhista = false;
        CursilhistaParaExcluir = null;
    }
}