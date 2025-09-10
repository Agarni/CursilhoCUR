using System.Collections.ObjectModel;
using MCC_CUR_NET9.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MCC_CUR_NET9.ViewModels.GED;

public partial class MensagensViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Mensagem> mensagens = new();

    [ObservableProperty]
    private Mensagem? mensagemSelecionada;

    [RelayCommand]
    private void Novo()
    {
        MensagemSelecionada = new Mensagem();
    }

    [RelayCommand]
    private void Editar(Mensagem mensagem)
    {
        MensagemSelecionada = mensagem;
    }

    [RelayCommand]
    private void Salvar()
    {
        if (MensagemSelecionada != null && !Mensagens.Contains(MensagemSelecionada))
            Mensagens.Add(MensagemSelecionada);
        MensagemSelecionada = null;
    }

    [RelayCommand]
    private void Cancelar()
    {
        MensagemSelecionada = null;
    }
}
