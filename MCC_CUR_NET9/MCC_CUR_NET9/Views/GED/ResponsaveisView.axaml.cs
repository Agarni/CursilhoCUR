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
                if (DataContext is ResponsaveisViewModel viewModel)
                    viewModel.AtualizarResponsaveisFiltrados();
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

        private void EditarResponsavel_Click(object? sender, RoutedEventArgs e)
        {
            if (DataContext is ResponsaveisViewModel vm && sender is Button { DataContext: Models.Responsavel responsavel })
                vm.EditarCommand.Execute(responsavel);
        }

        private void ExcluirResponsavel_Click(object? sender, RoutedEventArgs e)
        {
            if (DataContext is ResponsaveisViewModel vm && sender is Button { DataContext: Models.Responsavel responsavel })
                vm.ExcluirCommand.Execute(responsavel);
        }
    }
}
