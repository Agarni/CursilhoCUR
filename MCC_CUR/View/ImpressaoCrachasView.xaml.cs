using MahApps.Metro.Controls;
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
using System.Windows.Shapes;
using Utileco;

namespace MCC_CUR.View
{
    /// <summary>
    /// Interaction logic for ImpressaoCrachasView.xaml
    /// </summary>
    public partial class ImpressaoCrachasView : UserControl
    {
        public ImpressaoCrachasView()
        {
            InitializeComponent();
        }

        private void rbResponsaveis_Loaded(object sender, RoutedEventArgs e)
        {
            // Cor do nome
            var corNome = Util.Settings.Get("CorNome");
            if (!string.IsNullOrEmpty(corNome))
            {
                (DataContext as ViewModel.ImpressaoCrachasViewModel)
                    .CorNome = Helpers.HelpersMCC.HexaToSysColor(corNome);
            }

            // Cor da cidade
            var corCidade = Util.Settings.Get("CorCidade");
            if (!string.IsNullOrEmpty(corCidade))
            {
                (DataContext as ViewModel.ImpressaoCrachasViewModel)
                    .CorCidade = Helpers.HelpersMCC.HexaToSysColor(corCidade);
            }
        }

        private void MetroWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Util.Settings.Update("CorNome", clrNome.SelectedColor.Value.ToString());
            Util.Settings.Update("CorCidade", clrCidade.SelectedColor.Value.ToString());
        }
    }
}
