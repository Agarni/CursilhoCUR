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

        public ResponsaveisViewModel()
        {
            // Dados de exemplo para teste visual
            Responsaveis.Add(new Responsavel { Nome = "Maria Silva", Email = "maria@email.com", Telefones = "(11) 99999-0000", Profissao = "Professora" });
            Responsaveis.Add(new Responsavel { Nome = "João Souza", Email = "joao@email.com", Telefones = "(21) 98888-1111", Profissao = "Engenheiro" });
        }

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
