using Avalonia.Controls;

namespace CursilhoCUR.Views.GED
{
    public partial class MensagensView : UserControl
    {
        public MensagensView()
        {
            this.DataContext = new CursilhoCUR.ViewModels.GED.MensagensViewModel();
            InitializeComponent();
        }
    }
}
