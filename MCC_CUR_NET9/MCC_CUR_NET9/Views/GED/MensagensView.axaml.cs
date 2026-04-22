using Avalonia.Controls;

namespace MCC_CUR_NET9.Views.GED
{
    public partial class MensagensView : UserControl
    {
        public MensagensView()
        {
            this.DataContext = new MCC_CUR_NET9.ViewModels.GED.MensagensViewModel();
            InitializeComponent();
        }
    }
}
