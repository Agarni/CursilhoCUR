using System.Collections.ObjectModel;
using MCC_CUR_NET9.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MCC_CUR_NET9.ViewModels.GED
{
    public partial class ResponsaveisViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Responsavel> responsaveis = new();

        [ObservableProperty]
        private Responsavel? responsavelSelecionado;

        [RelayCommand]
        private void Novo()
        {
            ResponsavelSelecionado = new Responsavel();
        }

        [RelayCommand]
        private void Editar(Responsavel responsavel)
        {
            ResponsavelSelecionado = responsavel;
        }

        [RelayCommand]
        private void Salvar()
        {
            if (ResponsavelSelecionado != null && !Responsaveis.Contains(ResponsavelSelecionado))
                Responsaveis.Add(ResponsavelSelecionado);
            ResponsavelSelecionado = null;
        }

        [RelayCommand]
        private void Cancelar()
        {
            ResponsavelSelecionado = null;
        }
    }
}
