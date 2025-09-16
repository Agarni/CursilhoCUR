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

        private async void ExecuteSalvar()
        {
            if (CursilhoSelecionado == null) return;

            try
            {
                using var context = new MCC_CUR_NET9.Dados.CursilhoDbContext();
                
                if (SelectedListItem != null)
                {
                    // Editando existente - atualiza no banco
                    var cursilhoExistente = await context.Cursilhos.FindAsync(SelectedListItem.CursilhoId);
                    if (cursilhoExistente != null)
                    {
                        cursilhoExistente.DescricaoCursilho = CursilhoSelecionado.DescricaoCursilho;
                        cursilhoExistente.TemaCursilho = CursilhoSelecionado.TemaCursilho;
                        cursilhoExistente.LemaCursilho = CursilhoSelecionado.LemaCursilho;
                        cursilhoExistente.DataInicioCUR = CursilhoSelecionado.DataInicioCUR;
                        cursilhoExistente.DataFimCUR = CursilhoSelecionado.DataFimCUR;
                        cursilhoExistente.CidadeId = CursilhoSelecionado.CidadeId;
                        
                        await context.SaveChangesAsync();
                        
                        // Atualiza na lista local
                        var idx = Cursilhos.IndexOf(SelectedListItem);
                        if (idx >= 0)
                        {
                            Cursilhos[idx] = cursilhoExistente;
                        }
                        
                        System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Cursilho {cursilhoExistente.DescricaoCursilho} atualizado no banco");
                    }
                }
                else
                {
                    // Novo cursilho - salva no banco
                    context.Cursilhos.Add(CursilhoSelecionado);
                    await context.SaveChangesAsync();
                    
                    // Adiciona na lista local
                    Cursilhos.Add(CursilhoSelecionado);
                    
                    System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Novo cursilho {CursilhoSelecionado.DescricaoCursilho} salvo no banco");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CursilhosViewModel: Erro ao salvar cursilho: {ex.Message}");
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