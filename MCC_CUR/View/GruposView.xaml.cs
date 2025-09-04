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
    /// Interaction logic for GruposView.xaml
    /// </summary>
    public partial class GruposView : UserControl
    {
        public GruposView()
        {
            InitializeComponent();
        }

        private async void BtnNovoGrupo_Click(object sender, RoutedEventArgs e)
        {
            var dataContext = (this.DataContext as GruposViewModel);
            var posGrupo = dataContext.ListaGrupos.IndexOf(dataContext.GrupoSelecionado);

            if ((sender as Button).Name == "btnNovoGrupo")
            {
                dataContext.NovoGrupo();
            }

            var vwGrupo = new CadastroSimplesView()
            {
                DataContext = dataContext
            };

            BindingExpression bindingExpression = vwGrupo.txtDescricao.GetBindingExpression(TextBox.TextProperty);
            Binding binding = bindingExpression?.ParentBinding ?? new Binding();
            binding.Path = new PropertyPath("GrupoSelecionado.Nome");
            binding.Mode = BindingMode.TwoWay;
            binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
            binding.NotifyOnValidationError = true;
            binding.ValidatesOnDataErrors = true;
            vwGrupo.txtDescricao.SetBinding(TextBox.TextProperty, binding);
            vwGrupo.txtTituloCadastro.Text = "Cadastro de grupo";
            var permiteEdicao = !dataContext.GrupoSelecionado.Nome?.ToUpper().Contains("#SEM GRUPO#") ?? true;
            vwGrupo.btnConfirma.IsEnabled = permiteEdicao;
            vwGrupo.txtDescricao.IsReadOnly = !permiteEdicao;

            bool sucesso = false;

            while (!sucesso)
            {
                var result = await DialogHost.Show(vwGrupo, "RootDialog");

                if ((bool)result)
                {
                    sucesso = dataContext.AtualizarGrupo();
                }
                else
                {
                    // Recarrega valores e posiciona no responsável selecionado
                    dataContext.CarregarGrupos();
                    dataContext.GrupoSelecionado = (posGrupo >= 0 ?
                        dataContext.ListaGrupos.ElementAt(posGrupo) : null);
                    sucesso = true;
                }
            }
        }

        private void BtnGrupo_Click(object sender, RoutedEventArgs e)
        {
            BtnNovoGrupo_Click(sender, e);
        }
    }
}
