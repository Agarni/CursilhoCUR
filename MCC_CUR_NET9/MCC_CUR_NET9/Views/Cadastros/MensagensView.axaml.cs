using Avalonia.Controls;
using MCC_CUR_NET9.ViewModels.Cadastros;

namespace MCC_CUR_NET9.Views.Cadastros
{
    public partial class MensagensView : UserControl
    {
        public MensagensView()
        {
            InitializeComponent();
            DataContext = new MensagensViewModel();
        }
    }
}