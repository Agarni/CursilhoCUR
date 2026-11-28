using System.Collections.ObjectModel;
using System.Windows.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Messages;
using MCC_CUR_NET9.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.ViewModels.GED
{
    public partial class CursilhosViewModel : BaseGedCrudViewModel<Cursilho>
    {
        private readonly ICidadeService _cidadeService;

        [ObservableProperty]
        private ObservableCollection<Cursilho> cursilhos = new();

        [ObservableProperty]
        private Cursilho? cursilhoSelecionado;

        [ObservableProperty]
        private string taxaResponsavelTexto = "0";

        [ObservableProperty]
        private string taxaCursilhistaTexto = "0";

        private readonly Cursilho cursilhoVazio = new();
        public Cursilho CursilhoParaEdicao => CursilhoSelecionado ?? cursilhoVazio;

        partial void OnCursilhoSelecionadoChanged(Cursilho? value) =>
            OnPropertyChanged(nameof(CursilhoParaEdicao));

    [ObservableProperty]
    private Cursilho? selectedListItem;

        [ObservableProperty]
        private string deleteConfirmMessage = "Deseja realmente excluir o cursilho:";

        [ObservableProperty]
        private bool isCascadeDeleteConfirmationRequested;

        public string DeleteConfirmButtonText => IsCascadeDeleteConfirmationRequested ? "Excluir tudo" : "Excluir";

        [ObservableProperty]
        private bool isNovoCursilho;

        [ObservableProperty]
        private ObservableCollection<Cidade> cidadesDisponiveis = new();


        partial void OnIsCascadeDeleteConfirmationRequestedChanged(bool value)
        {
            OnPropertyChanged(nameof(DeleteConfirmButtonText));
        }

        // Explicit ICommand properties
        public ICommand NovoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand SalvarCommand { get; }
        public ICommand CancelarCommand { get; }
        public ICommand ExcluirCommand { get; }

        public CursilhosViewModel()
        {
            _cidadeService = ServiceLocator.GetService<ICidadeService>() ?? throw new InvalidOperationException("CidadeService não encontrado");

            // Carrega as cidades disponíveis
            CidadesDisponiveis = _cidadeService.GetCidadesAtivas();

            // Carrega cursilhos do banco de dados
            _ = LoadCursilhosFromDatabaseAsync();

            // Inicializa comandos
            NovoCommand = new RelayCommand(ExecuteNovo);
            EditarCommand = new RelayCommand<Cursilho?>(ExecuteEditar);
            SalvarCommand = new AsyncRelayCommand(ExecuteSalvarAsync);
            CancelarCommand = new RelayCommand(ExecuteCancelar);
            ExcluirCommand = new AsyncRelayCommand<Cursilho?>(ExecuteExcluirAsync);
        }

        private async Task LoadCursilhosFromDatabaseAsync()
        {
            try
            {
                using var context = new MCC_CUR_NET9.Dados.CursilhoDbContext();
                var cursilhosFromDb = await context.Cursilhos
                    .Include(c => c.Cidade)
                    .OrderBy(c => c.DescricaoCursilho)
                    .ToListAsync();

                Cursilhos.Clear();
                foreach (var cursilho in cursilhosFromDb)
                {
                    Cursilhos.Add(cursilho);
                }
                
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"CursilhosViewModel: Erro ao carregar cursilhos: {ex.Message}");
            }
        }

        private void ExecuteNovo()
        {
            TaxaResponsavelTexto = "0";
            TaxaCursilhistaTexto = "0";
            SelectedListItem = null;
            IsNovoCursilho = true;
            
            var cidadeId = CidadesDisponiveis.FirstOrDefault()?.CidadeId;
            
            CursilhoSelecionado = new Cursilho
            {
                DataInicioCUR = DateTime.Now,
                DataFimCUR = DateTime.Now.AddDays(2),
                TaxaResponsavel = 0,
                TaxaCursilhista = 0,
                CidadeId = cidadeId
            };
            
            
            if (cidadeId == 0)
            {
            }
        }

        private void ExecuteEditar(Cursilho? cursilho)
        {
            if (cursilho == null) return;

            TaxaResponsavelTexto = cursilho.TaxaResponsavel.ToString(System.Globalization.CultureInfo.CurrentCulture);
            TaxaCursilhistaTexto = cursilho.TaxaCursilhista.ToString(System.Globalization.CultureInfo.CurrentCulture);

            SelectedListItem = cursilho;
            IsNovoCursilho = false;

            CursilhoSelecionado = new Cursilho
            {
                CursilhoId = cursilho.CursilhoId,
                DescricaoCursilho = cursilho.DescricaoCursilho,
                TemaCursilho = cursilho.TemaCursilho,
                LemaCursilho = cursilho.LemaCursilho,
                DataInicioInscricoes = cursilho.DataInicioInscricoes,
                DataFimInscricoes = cursilho.DataFimInscricoes,
                DataInicioCUR = cursilho.DataInicioCUR,
                DataFimCUR = cursilho.DataFimCUR,
                TaxaResponsavel = cursilho.TaxaResponsavel,
                TaxaCursilhista = cursilho.TaxaCursilhista,
                CidadeId = cursilho.CidadeId,
                Cidade = CidadesDisponiveis.FirstOrDefault(c => c.CidadeId == cursilho.CidadeId)
            };
        }

        private async Task ExecuteSalvarAsync()
        {
            if (CursilhoSelecionado == null) 
            {
                return;
            }

            var salvouComSucesso = false;

            try
            {

                // Validações
                if (string.IsNullOrWhiteSpace(CursilhoSelecionado.DescricaoCursilho))
                {
                    await ServiceLocator.GetService<IDialogService>().ShowWarningDialogAsync("Campo obrigatório", "Informe a descrição do cursilho.");
                    return;
                }

                CursilhoSelecionado.DescricaoCursilho = CursilhoSelecionado.DescricaoCursilho.Trim();
                var erro = ValidacaoCadastro.PrimeiroErro(CursilhoSelecionado);
                if (erro != null)
                {
                    await ServiceLocator.GetService<IDialogService>().ShowWarningDialogAsync("Dados inválidos", erro);
                    return;
                }
                if (CursilhoSelecionado.DataInicioCUR == default || CursilhoSelecionado.DataFimCUR == default || CursilhoSelecionado.DataFimCUR.Date < CursilhoSelecionado.DataInicioCUR.Date)
                {
                    await ServiceLocator.GetService<IDialogService>().ShowWarningDialogAsync("Período inválido", "Informe datas válidas; o fim do cursilho não pode ser anterior ao início.");
                    return;
                }
                if (CursilhoSelecionado.DataInicioInscricoes is not { } inicioInscricoes ||
                    CursilhoSelecionado.DataFimInscricoes is not { } fimInscricoes ||
                    inicioInscricoes == default || fimInscricoes == default)
                {
                    await ServiceLocator.GetService<IDialogService>().ShowWarningDialogAsync("Período de inscrições", "Informe as datas de início e fim das inscrições.");
                    return;
                }
                if (!ValidacaoCadastro.PeriodosValidos(inicioInscricoes, fimInscricoes, CursilhoSelecionado.DataInicioCUR, CursilhoSelecionado.DataFimCUR))
                {
                    await ServiceLocator.GetService<IDialogService>().ShowWarningDialogAsync("Período de inscrições inválido", "O fim das inscrições deve ser igual ou posterior ao início das inscrições e anterior ao início do cursilho.");
                    return;
                }
                var cultura = System.Globalization.CultureInfo.CurrentCulture;
                if (!ValidacaoCadastro.TaxaValida(TaxaResponsavelTexto, cultura, out var taxaResponsavel) ||
                    !ValidacaoCadastro.TaxaValida(TaxaCursilhistaTexto, cultura, out var taxaCursilhista))
                {
                    await ServiceLocator.GetService<IDialogService>().ShowWarningDialogAsync("Taxa inválida", "Informe taxas numéricas não negativas, com até duas casas decimais e valor máximo de 99.999.999,99.");
                    return;
                }
                CursilhoSelecionado.TaxaResponsavel = taxaResponsavel;
                CursilhoSelecionado.TaxaCursilhista = taxaCursilhista;

                using var context = new MCC_CUR_NET9.Dados.CursilhoDbContext();
                
                // Sincroniza CidadeId a partir da Cidade selecionada no ComboBox
                if (CursilhoSelecionado.Cidade != null)
                {
                    CursilhoSelecionado.CidadeId = CursilhoSelecionado.Cidade.CidadeId;
                }
                
                // Verifica se CidadeId existe (se informado)
                if (CursilhoSelecionado.CidadeId.HasValue && CursilhoSelecionado.CidadeId > 0)
                {
                    var cidadeExists = await context.Cidades.AnyAsync(c => c.CidadeId == CursilhoSelecionado.CidadeId);
                    if (!cidadeExists)
                    {
                        await ServiceLocator.GetService<IDialogService>().ShowWarningDialogAsync("Cidade inválida", "Selecione uma cidade válida.");
                        return;
                    }
                }
                else
                {
                    CursilhoSelecionado.CidadeId = null;
                }
                
                if (SelectedListItem != null)
                {
                    // Editando existente - atualiza no banco
                    var cursilhoExistente = await context.Cursilhos.FindAsync(SelectedListItem.CursilhoId);
                    if (cursilhoExistente != null)
                    {
                        cursilhoExistente.DescricaoCursilho = CursilhoSelecionado.DescricaoCursilho;
                        cursilhoExistente.TemaCursilho = CursilhoSelecionado.TemaCursilho;
                        cursilhoExistente.LemaCursilho = CursilhoSelecionado.LemaCursilho;
                        cursilhoExistente.DataInicioInscricoes = CursilhoSelecionado.DataInicioInscricoes;
                        cursilhoExistente.DataFimInscricoes = CursilhoSelecionado.DataFimInscricoes;
                        cursilhoExistente.DataInicioCUR = CursilhoSelecionado.DataInicioCUR;
                        cursilhoExistente.DataFimCUR = CursilhoSelecionado.DataFimCUR;
                        cursilhoExistente.TaxaResponsavel = CursilhoSelecionado.TaxaResponsavel;
                        cursilhoExistente.TaxaCursilhista = CursilhoSelecionado.TaxaCursilhista;
                        cursilhoExistente.CidadeId = CursilhoSelecionado.CidadeId;
                        
                        await context.SaveChangesAsync();
                        salvouComSucesso = true;
                    }
                    else
                    {
                        await ServiceLocator.GetService<IDialogService>().ShowWarningDialogAsync("Cursilho não encontrado", "O cursilho não foi encontrado para atualização.");
                        return;
                    }
                }
                else
                {
                    // Novo cursilho - salva no banco

                    // Salva uma entidade limpa (sem navegações) para evitar conflito de tracking com Cidade do ComboBox
                    var novoCursilho = new Cursilho
                    {
                        DescricaoCursilho = CursilhoSelecionado.DescricaoCursilho,
                        TemaCursilho = CursilhoSelecionado.TemaCursilho,
                        LemaCursilho = CursilhoSelecionado.LemaCursilho,
                        DataInicioInscricoes = CursilhoSelecionado.DataInicioInscricoes,
                        DataFimInscricoes = CursilhoSelecionado.DataFimInscricoes,
                        DataInicioCUR = CursilhoSelecionado.DataInicioCUR,
                        DataFimCUR = CursilhoSelecionado.DataFimCUR,
                        TaxaResponsavel = CursilhoSelecionado.TaxaResponsavel,
                        TaxaCursilhista = CursilhoSelecionado.TaxaCursilhista,
                        CidadeId = CursilhoSelecionado.CidadeId
                    };
                    context.Cursilhos.Add(novoCursilho);
                    
                    await context.SaveChangesAsync();
                    
                    salvouComSucesso = true;
                }

                if (salvouComSucesso)
                {
                    await LoadCursilhosFromDatabaseAsync();
                    WeakReferenceMessenger.Default.Send(new DatabaseChangedMessage());
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"CursilhosViewModel: Erro ao salvar cursilho: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"CursilhosViewModel: Inner exception: {ex.InnerException?.Message}");
                System.Diagnostics.Trace.TraceError($"CursilhosViewModel: Stack trace: {ex.StackTrace}");
                await ServiceLocator.GetService<IDialogService>().ShowErrorDialogAsync("Erro ao salvar cursilho", ex.Message);
                return;
            }

            if (salvouComSucesso)
            {
                CursilhoSelecionado = null;
                SelectedListItem = null;
                IsNovoCursilho = false;
            }
        }

        private void ExecuteCancelar()
        {
        CursilhoSelecionado = null;
        SelectedListItem = null;
        IsNovoCursilho = false;
        DeleteConfirmMessage = "Deseja realmente excluir o cursilho:";
        IsCascadeDeleteConfirmationRequested = false;
        ResetCrudState();
        }

        private async Task ExecuteExcluirAsync(Cursilho? cursilho)
        {
            if (cursilho == null) return;

            var dialog = ServiceLocator.GetService<IDialogService>();
            if (!await dialog.ShowConfirmDialogAsync("Confirma exclusão?", $"Deseja realmente excluir o cursilho \"{cursilho.DescricaoCursilho}\"?")) return;

            try
            {
                using var context = new MCC_CUR_NET9.Dados.CursilhoDbContext();
                var cursilhoId = cursilho.CursilhoId;
                var cursilhoToDelete = await context.Cursilhos.FindAsync(cursilhoId);
                if (cursilhoToDelete == null)
                {
                    await dialog.ShowWarningDialogAsync("Exclusão impedida", "Cursilho não encontrado para exclusão.");
                    return;
                }

                var gruposCount = await context.Grupos.CountAsync(g => g.CursilhoId == cursilhoId);
                var candidatosCount = await context.Candidatos.CountAsync(c => c.CursilhoId == cursilhoId);
                var responsaveisCount = await context.Responsaveis.CountAsync(r => r.CursilhoId == cursilhoId);
                var totalRelacionados = gruposCount + candidatosCount + responsaveisCount;
                if (totalRelacionados > 0 && !await dialog.ShowConfirmDialogAsync(
                    "Confirmar exclusão dos cadastros associados",
                    $"Este cursilho possui {gruposCount} grupo(s), {candidatosCount} candidato(s) e {responsaveisCount} responsável(is) associado(s). Confirmar exclusão de todos os cadastros associados?",
                    "Excluir tudo")) return;

                await using var transaction = await context.Database.BeginTransactionAsync();

                if (totalRelacionados > 0)
                {
                    var responsaveis = await context.Responsaveis.Where(r => r.CursilhoId == cursilhoId).ToListAsync();
                    var candidatos = await context.Candidatos.Where(c => c.CursilhoId == cursilhoId).ToListAsync();
                    var grupos = await context.Grupos.Where(g => g.CursilhoId == cursilhoId).ToListAsync();

                    context.Responsaveis.RemoveRange(responsaveis);
                    context.Candidatos.RemoveRange(candidatos);
                    context.Grupos.RemoveRange(grupos);
                }

                context.Cursilhos.Remove(cursilhoToDelete);
                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                Cursilhos.Remove(cursilho);
                WeakReferenceMessenger.Default.Send(new DatabaseChangedMessage());
                ExecuteCancelar();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"CursilhosViewModel: Erro ao excluir cursilho: {ex.Message}");
                System.Diagnostics.Trace.TraceError($"CursilhosViewModel: Inner exception: {ex.InnerException?.Message}");

                await dialog.ShowErrorDialogAsync("Erro ao excluir cursilho", ex.Message);
            }
        }
    }
}
