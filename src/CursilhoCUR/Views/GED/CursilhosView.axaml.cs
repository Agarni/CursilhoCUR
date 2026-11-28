using Avalonia.Controls;
using CursilhoCUR.ViewModels.GED;

namespace CursilhoCUR.Views.GED
{
    public partial class CursilhosView : UserControl
    {
        public CursilhosView()
        {
            DataContext = new CursilhosViewModel();
            InitializeComponent();
        }
    }
}