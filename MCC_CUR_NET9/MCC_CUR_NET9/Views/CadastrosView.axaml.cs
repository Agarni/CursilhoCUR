using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MCC_CUR_NET9.ViewModels;

namespace MCC_CUR_NET9.Views;

public partial class CadastrosView : UserControl
{
    private bool _isConfigured;

    public CadastrosView()
    {
        DataContext = new CadastrosViewModel();
        AvaloniaXamlLoader.Load(this);
        
        this.Loaded += OnCadastrosViewLoaded;
    }
    
    private void OnCadastrosViewLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_isConfigured)
        {
            if (DataContext is CadastrosViewModel viewModel)
                viewModel.AtualizarListagem();
            return;
        }

        var vm = (CadastrosViewModel)DataContext!;
        vm.CursilhoPadrao = MainWindowViewModel.Config.CursilhoPadrao;

        _isConfigured = true;
    }

    private void EditarCursilhista_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is CadastrosViewModel vm && sender is Button { DataContext: Models.Candidato candidato })
            vm.EditarCursilhistaCommand.Execute(candidato);
    }

    private void ExcluirCursilhista_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is CadastrosViewModel vm && sender is Button { DataContext: Models.Candidato candidato })
            vm.SolicitarExclusaoCursilhistaCommand.Execute(candidato);
    }
}
