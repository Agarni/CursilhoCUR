using System.Collections.ObjectModel;
using System.Windows.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;

namespace MCC_CUR_NET9.ViewModels.GED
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
        private string deleteConfirmMessage = "Deseja realmente excluir o cursilho:";

        [ObservableProperty]
        private bool isCascadeDeleteConfirmationRequested;

        public string DeleteConfirmButtonText => IsCascadeDeleteConfirmationRequested ? "Excluir tudo" : "Excluir";

        [ObservableProperty]
        private bool isNovoCursilho;

        [ObservableProperty]
        private ObservableCollection<Cidade> cidadesDisponiveis = new();

        private Cursilho? _pendingDelete;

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
        public ICommand ConfirmDeleteCommand { get; }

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
            SalvarCommand = new RelayCommand(ExecuteSalvar);
            CancelarCommand = new RelayCommand(ExecuteCancelar);
            ExcluirCommand = new RelayCommand<Cursilho?>(ExecuteExcluir);
            ConfirmDeleteCommand = new RelayCommand(ExecuteConfirmDelete);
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
                
                System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Carregados {cursilhosFromDb.Count} cursilhos do banco");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Erro ao carregar cursilhos: {ex.Message}");
            }
        }

        private void ExecuteNovo()
        {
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
            
            System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: ExecuteNovo chamado");
            System.Diagnostics.Debug.WriteLine($"CidadeId configurado: {cidadeId}");
            System.Diagnostics.Debug.WriteLine($"Cidades disponíveis: {CidadesDisponiveis.Count}");
            
            if (cidadeId == 0)
            {
                System.Diagnostics.Debug.WriteLine("CursilhosViewModel: AVISO - Nenhuma cidade disponível!");
            }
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
                TaxaResponsavel = cursilho.TaxaResponsavel,
                TaxaCursilhista = cursilho.TaxaCursilhista,
                CidadeId = cursilho.CidadeId,
                Cidade = CidadesDisponiveis.FirstOrDefault(c => c.CidadeId == cursilho.CidadeId)
            };
        }

        private async void ExecuteSalvar()
        {
            if (CursilhoSelecionado == null) 
            {
                System.Diagnostics.Debug.WriteLine("CursilhosViewModel: Erro - CursilhoSelecionado é null");
                return;
            }

            var salvouComSucesso = false;

            try
            {
                System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Iniciando salvamento...");
                System.Diagnostics.Debug.WriteLine($"Descrição: {CursilhoSelecionado.DescricaoCursilho}");
                System.Diagnostics.Debug.WriteLine($"CidadeId: {CursilhoSelecionado.CidadeId}");
                System.Diagnostics.Debug.WriteLine($"IsNovoCursilho: {IsNovoCursilho}");
                System.Diagnostics.Debug.WriteLine($"SelectedListItem: {SelectedListItem?.DescricaoCursilho ?? "NULL"}");

                // Validações
                if (string.IsNullOrWhiteSpace(CursilhoSelecionado.DescricaoCursilho))
                {
                    System.Diagnostics.Debug.WriteLine("CursilhosViewModel: Erro - Descrição é obrigatória");
                    return;
                }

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
                        System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Erro - CidadeId {CursilhoSelecionado.CidadeId} não existe");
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
                    System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Editando cursilho existente ID: {SelectedListItem.CursilhoId}");
                    var cursilhoExistente = await context.Cursilhos.FindAsync(SelectedListItem.CursilhoId);
                    if (cursilhoExistente != null)
                    {
                        cursilhoExistente.DescricaoCursilho = CursilhoSelecionado.DescricaoCursilho;
                        cursilhoExistente.TemaCursilho = CursilhoSelecionado.TemaCursilho;
                        cursilhoExistente.LemaCursilho = CursilhoSelecionado.LemaCursilho;
                        cursilhoExistente.DataInicioCUR = CursilhoSelecionado.DataInicioCUR;
                        cursilhoExistente.DataFimCUR = CursilhoSelecionado.DataFimCUR;
                        cursilhoExistente.TaxaResponsavel = CursilhoSelecionado.TaxaResponsavel;
                        cursilhoExistente.TaxaCursilhista = CursilhoSelecionado.TaxaCursilhista;
                        cursilhoExistente.CidadeId = CursilhoSelecionado.CidadeId;
                        
                        System.Diagnostics.Debug.WriteLine("CursilhosViewModel: Salvando alterações no banco...");
                        await context.SaveChangesAsync();
                        System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Cursilho {cursilhoExistente.DescricaoCursilho} atualizado no banco com sucesso");
                        salvouComSucesso = true;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Erro - Cursilho com ID {SelectedListItem.CursilhoId} não encontrado no banco");
                        return;
                    }
                }
                else
                {
                    // Novo cursilho - salva no banco
                    System.Diagnostics.Debug.WriteLine("CursilhosViewModel: Criando novo cursilho...");

                    // Salva uma entidade limpa (sem navegações) para evitar conflito de tracking com Cidade do ComboBox
                    var novoCursilho = new Cursilho
                    {
                        DescricaoCursilho = CursilhoSelecionado.DescricaoCursilho,
                        TemaCursilho = CursilhoSelecionado.TemaCursilho,
                        LemaCursilho = CursilhoSelecionado.LemaCursilho,
                        DataInicioCUR = CursilhoSelecionado.DataInicioCUR,
                        DataFimCUR = CursilhoSelecionado.DataFimCUR,
                        TaxaResponsavel = CursilhoSelecionado.TaxaResponsavel,
                        TaxaCursilhista = CursilhoSelecionado.TaxaCursilhista,
                        CidadeId = CursilhoSelecionado.CidadeId
                    };
                    context.Cursilhos.Add(novoCursilho);
                    
                    System.Diagnostics.Debug.WriteLine("CursilhosViewModel: Salvando novo cursilho no banco...");
                    await context.SaveChangesAsync();
                    
                    System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Novo cursilho salvo com ID: {novoCursilho.CursilhoId}");
                    System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Novo cursilho {CursilhoSelecionado.DescricaoCursilho} salvo no banco com sucesso");
                    salvouComSucesso = true;
                }

                if (salvouComSucesso)
                {
                    await LoadCursilhosFromDatabaseAsync();
                    await NotifyMainWindowCursilhoChanged();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Erro ao salvar cursilho: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Inner exception: {ex.InnerException?.Message}");
                System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Stack trace: {ex.StackTrace}");
                return;
            }

            if (salvouComSucesso)
            {
                CursilhoSelecionado = null;
                SelectedListItem = null;
                IsNovoCursilho = false;
                System.Diagnostics.Debug.WriteLine("CursilhosViewModel: Popup fechado e estados limpos");
            }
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
            DeleteConfirmMessage = "Deseja realmente excluir o cursilho:";
            IsCascadeDeleteConfirmationRequested = false;
            DeleteBlockedMessage = string.Empty;
        }

        private void ExecuteExcluir(Cursilho? cursilho)
        {
            if (cursilho == null) return;

            _pendingDelete = cursilho;
            PendingDeleteName = cursilho.DescricaoCursilho;
            DeleteConfirmMessage = "Deseja realmente excluir o cursilho:";
            IsCascadeDeleteConfirmationRequested = false;
            ShowDeleteBlocked = false;
            DeleteBlockedMessage = string.Empty;
            ShowDeleteConfirm = true;
        }

        private async void ExecuteConfirmDelete()
        {
            if (_pendingDelete == null || !Cursilhos.Contains(_pendingDelete))
            {
                return;
            }

            try
            {
                System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Iniciando exclusão do cursilho ID: {_pendingDelete.CursilhoId}");

                using var context = new MCC_CUR_NET9.Dados.CursilhoDbContext();
                var cursilhoId = _pendingDelete.CursilhoId;
                var cursilhoToDelete = await context.Cursilhos.FindAsync(cursilhoId);

                if (cursilhoToDelete == null)
                {
                    ShowDeleteConfirm = false;
                    DeleteBlockedMessage = "Cursilho não encontrado para exclusão.";
                    ShowDeleteBlocked = true;
                    return;
                }

                var gruposCount = await context.Grupos.CountAsync(g => g.CursilhoId == cursilhoId);
                var candidatosCount = await context.Candidatos.CountAsync(c => c.CursilhoId == cursilhoId);
                var responsaveisCount = await context.Responsaveis.CountAsync(r => r.CursilhoId == cursilhoId);
                var totalRelacionados = gruposCount + candidatosCount + responsaveisCount;

                if (totalRelacionados > 0 && !IsCascadeDeleteConfirmationRequested)
                {
                    DeleteConfirmMessage =
                        $"Este cursilho possui {gruposCount} grupo(s), {candidatosCount} candidato(s) e {responsaveisCount} responsável(is) associado(s). Confirmar exclusão de todos os cadastros associados?";
                    IsCascadeDeleteConfirmationRequested = true;
                    return;
                }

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

                Cursilhos.Remove(_pendingDelete);
                await NotifyMainWindowCursilhoChanged();
                ExecuteCancelar();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Erro ao excluir cursilho: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Inner exception: {ex.InnerException?.Message}");

                ShowDeleteConfirm = false;
                DeleteBlockedMessage = $"Erro ao excluir cursilho: {ex.Message}";
                ShowDeleteBlocked = true;
            }
        }
        
        private async Task NotifyMainWindowCursilhoChanged()
        {
            try
            {
                // Busca o MainWindowViewModel para atualizar a lista de cursilhos
                if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
                    desktop.MainWindow?.DataContext is MCC_CUR_NET9.ViewModels.MainWindowViewModel mainVm)
                {
                    System.Diagnostics.Debug.WriteLine("CursilhosViewModel: Notificando MainWindow sobre mudanças...");
                    
                    // Recarrega a lista de cursilhos no MainWindow
                    await mainVm.LoadCursilhosFromDatabase();
                    
                    System.Diagnostics.Debug.WriteLine("CursilhosViewModel: MainWindow atualizado com sucesso");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("CursilhosViewModel: Não foi possível acessar MainWindowViewModel");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Erro ao notificar MainWindow: {ex.Message}");
            }
        }
    }
}
