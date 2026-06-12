using Avalonia.Controls;
using MCC_CUR_NET9.ViewModels;
using MCC_CUR_NET9.ViewModels.GED;

namespace MCC_CUR_NET9.Views.GED
{
    public partial class GruposView : UserControl
    {
        private bool _isConfigured;

        public GruposView()
        {
            DataContext = new GruposViewModel();
            InitializeComponent();
            
            this.Loaded += OnGruposViewLoaded;
        }
        
        private void OnGruposViewLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (_isConfigured)
                return;

            var vm = (GruposViewModel)DataContext!;
            vm.CursilhoPadrao = MainWindowViewModel.Config.CursilhoPadrao;

            _isConfigured = true;
        }
    }
}
