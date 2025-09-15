using Avalonia.Controls;
using MCC_CUR_NET9.ViewModels.Cadastros;

namespace MCC_CUR_NET9.Views.Cadastros
{
    public partial class CursilhosView : UserControl
    {
        public CursilhosView()
        {
            InitializeComponent();
            DataContext = new CursilhosViewModel();
        }
    }
}