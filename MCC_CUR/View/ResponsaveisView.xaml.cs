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

namespace MCC_CUR.View
{
    /// <summary>
    /// Interaction logic for ResponsaveisView.xaml
    /// </summary>
    public partial class ResponsaveisView : UserControl
    {
        public ResponsaveisView()
        {
            InitializeComponent();
        }

        private async void BtnNovoResponsavel_Click(object sender, RoutedEventArgs e)
        {
            var dataContext = (this.DataContext as ResponsaveisViewModel);
            var posResponsavel = dataContext.ListaResponsaveis.IndexOf(dataContext.ResponsavelSelecionado);

            if ((sender as Button).Name == "btnNovoResponsavel")
            {
                dataContext.NovoResponsavel();
            }
            else
            {
                dataContext.CarregarResponsavel();
            }

            var vwResponsavel = new CadastroResponsavelView()
            {
                DataContext = dataContext
            };

            bool sucesso = false;

            while (!sucesso)
            {
                var result = await DialogHost.Show(vwResponsavel, "RootDialog");

                if ((bool)result)
                {
                    sucesso = dataContext.AtualizarResponsavel();
                }
                else
                {
                    // Recarrega valores e posiciona no responsável selecionado
                    dataContext.CarregarResponsaveis();
                    dataContext.ResponsavelSelecionado = (posResponsavel >= 0 ?
                        dataContext.ListaResponsaveis.ElementAt(posResponsavel) : null);
                    sucesso = true;
                }
            }
        }

        private void BtnResponsavel_Click(object sender, RoutedEventArgs e)
        {
            BtnNovoResponsavel_Click(sender, e);
        }
    }
}
