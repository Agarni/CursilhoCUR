using MaterialDesignThemes.Wpf;
using MCC_CUR.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Utileco;

namespace MCC_CUR.View
{
    /// <summary>
    /// Interaction logic for CandidatosView.xaml
    /// </summary>
    public partial class CandidatosView : UserControl
    {
        public CandidatosView()
        {
            InitializeComponent();

            this.DataContext = new CandidatosViewModel();
        }

        private async void BtnCandidato_Click(object sender, RoutedEventArgs e)
        {
            var dataContext = (this.DataContext as CandidatosViewModel);
            var posCandidato = dataContext.ListaCandidatos.IndexOf(dataContext.CandidatoSelecionado);

            if ((sender as Button).Name == "btnNovoCandidato")
            {
                dataContext.NovoCandidato();
            }
            else
            {
                // Localizando cidade do padrinho
                dataContext.PadrinhoCidadeSelecionado = dataContext.ListaCidadesSelecionaveis
                    .SingleOrDefault(c => c.CidadeId == dataContext.CandidatoSelecionado.PadrinhoCidade.CidadeId);
                dataContext.CandidatoSelecionado.Grupo = dataContext.ListaGruposSelecionaveis
                    .FirstOrDefault(g => g.GrupoId == dataContext.CandidatoSelecionado.Grupo?.GrupoId);
            }

            var vwCandidato = new CadastroCandidatoView()
            {
                DataContext = dataContext //.CandidatoSelecionado
            };

            bool sucesso = false;

            while (!sucesso)
            {
                var result = await DialogHost.Show(vwCandidato, "RootDialog");

                if ((bool)result)
                {
                    sucesso = dataContext.AtualizarCandidato();
                }
                else
                {
                    // Recarrega valores e posiciona no candidato selecionado
                    dataContext.CarregarCandidatos(dataContext.CidadeSelecionada.CidadeId);
                    dataContext.CandidatoSelecionado = (posCandidato >= 0 ?
                        dataContext.ListaCandidatos.ElementAt(posCandidato) : null);
                    sucesso = true;
                }
            }
        }
    }
}
