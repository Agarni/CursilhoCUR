using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MCC_CUR_NET9.ViewModels.GED;

public partial class MensagensViewModel : BaseGedCrudViewModel<Mensagem>
{
    private readonly IMensagemService _mensagemService;

    [ObservableProperty]
    private ObservableCollection<Mensagem> mensagens = new();

    [ObservableProperty]
    private Mensagem? mensagemSelecionada;

    [ObservableProperty]
    private Mensagem? selectedListItem;

    [ObservableProperty]
    private bool isNovaMensagem;

    // Explicit ICommand properties
    public ICommand NovoCommand { get; }
    public ICommand EditarCommand { get; }
    public ICommand SalvarCommand { get; }
    public ICommand CancelarCommand { get; }
    public ICommand ExcluirCommand { get; }
    public ICommand ConfirmDeleteCommand { get; }

    public MensagensViewModel()
    {
        _mensagemService = ServiceLocator.GetService<IMensagemService>();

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
            MensagemSelecionada.MensagemId = SelectedListItem.MensagemId;
        }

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
        ResetCrudState();
    }

    private void ExecuteExcluir(Mensagem? mensagem)
    {
        if (mensagem == null) return;

        MensagemSelecionada = null;
        ShowDeleteConfirm = false;
        ShowDeleteBlocked = false;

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
            var mensagens = await _mensagemService.GetAllMensagensAsync();

            Mensagens.Clear();
            foreach (var mensagem in mensagens)
                Mensagens.Add(mensagem);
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
            await _mensagemService.SaveMensagemAsync(mensagem);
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
            await _mensagemService.DeleteMensagemAsync(mensagem.MensagemId);
            Mensagens.Remove(mensagem);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao excluir mensagem: {ex.Message}");
        }
    }
}
