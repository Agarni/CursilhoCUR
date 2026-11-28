using System.Collections.ObjectModel;
using CursilhoCUR.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CursilhoCUR.ViewModels.GED;

public partial class CursilhoViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Cursilho> cursilhos = new();

    [ObservableProperty]
    private Cursilho? cursilhoSelecionado;

    [RelayCommand]
    private void Novo()
    {
        CursilhoSelecionado = new Cursilho();
    }

    [RelayCommand]
    private void Editar(Cursilho cursilho)
    {
        CursilhoSelecionado = cursilho;
    }

    [RelayCommand]
    private void Salvar()
    {
        if (CursilhoSelecionado != null && !Cursilhos.Contains(CursilhoSelecionado))
            Cursilhos.Add(CursilhoSelecionado);
        CursilhoSelecionado = null;
    }

    [RelayCommand]
    private void Cancelar()
    {
        CursilhoSelecionado = null;
    }
}
