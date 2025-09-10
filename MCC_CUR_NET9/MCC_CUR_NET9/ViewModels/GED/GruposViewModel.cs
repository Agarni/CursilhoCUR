using System.Collections.ObjectModel;
using MCC_CUR_NET9.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MCC_CUR_NET9.ViewModels.GED;

public partial class GruposViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Grupo> grupos = new();

    [ObservableProperty]
    private Grupo? grupoSelecionado;

    [RelayCommand]
    private void Novo()
    {
        GrupoSelecionado = new Grupo();
    }

    [RelayCommand]
    private void Editar(Grupo grupo)
    {
        GrupoSelecionado = grupo;
    }

    [RelayCommand]
    private void Salvar()
    {
        if (GrupoSelecionado != null && !Grupos.Contains(GrupoSelecionado))
            Grupos.Add(GrupoSelecionado);
        GrupoSelecionado = null;
    }

    [RelayCommand]
    private void Cancelar()
    {
        GrupoSelecionado = null;
    }
}
