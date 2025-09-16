using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Dados;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MCC_CUR_NET9.ViewModels.GED;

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
        // Inicializa comandos
        NovoCommand = new RelayCommand(ExecuteNovo);
        EditarCommand = new RelayCommand<Mensagem?>(ExecuteEditar);
        SalvarCommand = new RelayCommand(ExecuteSalvar);
        CancelarCommand = new RelayCommand(ExecuteCancelar);
        ExcluirCommand = new RelayCommand<Mensagem?>(ExecuteExcluir);
        ConfirmDeleteCommand = new RelayCommand(ExecuteConfirmDelete);

        // Carrega dados do banco de dados
        LoadMensagensFromDatabaseAsync();
    }

    private void ExecuteNovo()
    {
        // Garante que apenas o editor esteja aberto
        ShowDeleteConfirm = false;
        ShowDeleteBlocked = false;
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

        // Garante que apenas o editor esteja aberto
        ShowDeleteConfirm = false;
        ShowDeleteBlocked = false;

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

        if (!IsNovaMensagem && SelectedListItem != null)
        {
            // Editando existente - copia ID do original
            MensagemSelecionada.MensagemId = SelectedListItem.MensagemId;
        }

        // Salva no banco de dados
        SaveMensagemToDatabaseAsync(MensagemSelecionada);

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

        // Garante que apenas o popup de exclusão ou bloqueio esteja aberto
        MensagemSelecionada = null;
        ShowDeleteConfirm = false;
        ShowDeleteBlocked = false;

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
        if (_pendingDelete != null)
        {
            DeleteMensagemFromDatabaseAsync(_pendingDelete);
        }

        _pendingDelete = null;
        PendingDeleteName = string.Empty;
        ShowDeleteConfirm = false;
    }

    private async void LoadMensagensFromDatabaseAsync()
    {
        try
        {
            using var context = new CursilhoDbContext();
            
            var mensagens = await context.Mensagens
                .OrderBy(m => m.NomeMensagem)
                .ToListAsync();

            Mensagens.Clear();
            foreach (var mensagem in mensagens)
            {
                Mensagens.Add(mensagem);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao carregar mensagens: {ex.Message}");
        }
    }

    private async void SaveMensagemToDatabaseAsync(Mensagem mensagem)
    {
        try
        {
            using var context = new CursilhoDbContext();
            
            if (mensagem.MensagemId == 0)
            {
                // Nova mensagem
                context.Mensagens.Add(mensagem);
            }
            else
            {
                // Atualizar existente
                context.Mensagens.Update(mensagem);
            }
            
            await context.SaveChangesAsync();
            
            // Recarrega lista
            LoadMensagensFromDatabaseAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao salvar mensagem: {ex.Message}");
        }
    }

    private async void DeleteMensagemFromDatabaseAsync(Mensagem mensagem)
    {
        try
        {
            using var context = new CursilhoDbContext();
            
            var mensagemToDelete = await context.Mensagens.FindAsync(mensagem.MensagemId);
            if (mensagemToDelete != null)
            {
                context.Mensagens.Remove(mensagemToDelete);
                await context.SaveChangesAsync();
                
                // Remove da lista local
                Mensagens.Remove(mensagem);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao excluir mensagem: {ex.Message}");
        }
    }
}
