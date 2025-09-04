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
    /// Interaction logic for CursilhosView.xaml
    /// </summary>
    public partial class CursilhosView : UserControl
    {
        public CursilhosView()
        {
            InitializeComponent();
        }

        private async void BtnNovoCursilho_Click(object sender, RoutedEventArgs e)
        {
            var dataContext = (this.DataContext as CursilhosViewModel);
            var posCursilho = dataContext.ListaCursilhos.IndexOf(dataContext.CursilhoSelecionado);

            if ((sender as Button).Name == "btnNovoCursilho")
            {
                dataContext.NovoCursilho();
            }
            else
            {
                dataContext.CarregarCursilho();
            }

            var vwCursilho = new CadastroCursilhoView()
            {
                DataContext = dataContext
            };

            bool sucesso = false;

            while (!sucesso)
            {
                var result = await DialogHost.Show(vwCursilho, "RootDialog");

                if ((bool)result)
                {
                    sucesso = dataContext.AtualizarCursilho();
                }
                else
                {
                    // Recarrega valores e posiciona no responsável selecionado
                    dataContext.CarregarCursilhos();
                    dataContext.CursilhoSelecionado = (posCursilho >= 0 ?
                        dataContext.ListaCursilhos.ElementAt(posCursilho) : null);
                    sucesso = true;
                }
            }
        }

        private void BtnCursilho_Click(object sender, RoutedEventArgs e)
        {
            BtnNovoCursilho_Click(sender, e);
        }
    }
}
