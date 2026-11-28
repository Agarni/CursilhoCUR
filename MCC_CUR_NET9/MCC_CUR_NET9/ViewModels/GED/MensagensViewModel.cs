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

    private readonly Mensagem mensagemVazia = new();
    public Mensagem MensagemParaEdicao => MensagemSelecionada ?? mensagemVazia;

    partial void OnMensagemSelecionadaChanged(Mensagem? value) =>
        OnPropertyChanged(nameof(MensagemParaEdicao));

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

    public MensagensViewModel()
    {
        _mensagemService = ServiceLocator.GetService<IMensagemService>();

        // Inicializa comandos
        NovoCommand = new RelayCommand(ExecuteNovo);
        EditarCommand = new RelayCommand<Mensagem?>(ExecuteEditar);
        SalvarCommand = new AsyncRelayCommand(ExecuteSalvarAsync);
        CancelarCommand = new RelayCommand(ExecuteCancelar);
        ExcluirCommand = new AsyncRelayCommand<Mensagem?>(ExecuteExcluirAsync);

        // Carrega dados do banco de dados
        _ = LoadMensagensFromDatabaseAsync();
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

    private async Task ExecuteSalvarAsync()
    {
        if (MensagemSelecionada == null) return;

        if (string.IsNullOrWhiteSpace(MensagemSelecionada.NomeMensagem))
        {
            await ServiceLocator.GetService<IDialogService>().ShowWarningDialogAsync("Campo obrigatório", "Informe o nome da mensagem ou meditação.");
            return;
        }

        MensagemSelecionada.NomeMensagem = MensagemSelecionada.NomeMensagem.Trim();
        var erro = ValidacaoCadastro.PrimeiroErro(MensagemSelecionada);
        if (erro != null)
        {
            await ServiceLocator.GetService<IDialogService>().ShowWarningDialogAsync("Dados inválidos", erro);
            return;
        }

        if (!IsNovaMensagem && SelectedListItem != null)
        {
            MensagemSelecionada.MensagemId = SelectedListItem.MensagemId;
        }

        try
        {
            MensagemSelecionada.NomeMensagem = MensagemSelecionada.NomeMensagem.Trim();
            await _mensagemService.SaveMensagemAsync(MensagemSelecionada);
            await LoadMensagensFromDatabaseAsync();
        }
        catch (Exception ex)
        {
            await ServiceLocator.GetService<IDialogService>().ShowErrorDialogAsync("Erro ao salvar", ex.Message);
            return;
        }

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

    private async Task ExecuteExcluirAsync(Mensagem? mensagem)
    {
        if (mensagem == null) return;
        var dialog = ServiceLocator.GetService<IDialogService>();
        try
        {
            if (await _mensagemService.PossuiResponsaveisAsync(mensagem.MensagemId))
            {
                await dialog.ShowWarningDialogAsync("Exclusão impedida", "Não é possível excluir: existem responsáveis associados.");
                return;
            }
            if (!await dialog.ShowConfirmDialogAsync("Confirma exclusão?", $"Deseja realmente excluir a mensagem ou meditação \"{mensagem.NomeMensagem}\"?")) return;
            await _mensagemService.DeleteMensagemAsync(mensagem.MensagemId);
            Mensagens.Remove(mensagem);
        }
        catch (InvalidOperationException ex)
        {
            await dialog.ShowWarningDialogAsync("Exclusão impedida", ex.Message);
        }
        catch (Exception ex)
        {
            await dialog.ShowErrorDialogAsync("Erro ao excluir mensagem", ex.Message);
        }
    }

    private async Task LoadMensagensFromDatabaseAsync()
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
            System.Diagnostics.Trace.TraceError($"Erro ao carregar mensagens: {ex.Message}");
        }
    }

}
