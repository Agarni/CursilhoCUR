using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MCC_CUR_NET9.ViewModels;
using MCC_CUR_NET9.ViewModels.GED;

namespace MCC_CUR_NET9.Views.GED
{
    public partial class ResponsaveisView : UserControl
    {
        private bool _isConfigured;

        public ResponsaveisView()
        {
            DataContext = new ResponsaveisViewModel();
            InitializeComponent();

            this.Loaded += OnResponsaveisViewLoaded;
        }
        
        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
        
        private void OnResponsaveisViewLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (_isConfigured)
            {
                ForceBindingsRefresh();
                return;
            }

            var vm = (ResponsaveisViewModel)DataContext!;
            vm.CursilhoPadrao = MainWindowViewModel.Config.CursilhoPadrao;

            _isConfigured = true;
        }

        private void FiltroEquipe_Checked(object? sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb
                && rb.IsChecked == true
                && rb.Tag is string tag
                && DataContext is ResponsaveisViewModel vm)
            {
                vm.FiltroEquipe = tag;
            }
        }

        private void ForceBindingsRefresh()
        {
            var current = DataContext;
            DataContext = null;
            DataContext = current;
            this.InvalidateMeasure();
            this.InvalidateArrange();
        }
    }
}
