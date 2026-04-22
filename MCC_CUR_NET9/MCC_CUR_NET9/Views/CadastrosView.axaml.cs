using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MCC_CUR_NET9.ViewModels;
using System.ComponentModel;

namespace MCC_CUR_NET9.Views;

public partial class CadastrosView : UserControl
{
    private bool _isConfigured;
    private MainWindowViewModel? _mainVm;
    private PropertyChangedEventHandler? _mainVmPropertyChangedHandler;

    public CadastrosView()
    {
        // Garante DataContext tipado para compiled bindings desde a carga inicial
        DataContext = new CadastrosViewModel();
        AvaloniaXamlLoader.Load(this);
        
        // Então tenta configurar o AppConfig quando a view estiver carregada
        this.Loaded += OnCadastrosViewLoaded;
        this.Unloaded += OnCadastrosViewUnloaded;
    }
    
    private void OnCadastrosViewLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_isConfigured)
        {
            return;
        }
        
        // Agora o MainWindow deve estar completamente inicializado
        if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
            desktop.MainWindow?.DataContext is MCC_CUR_NET9.ViewModels.MainWindowViewModel mainVm)
        {
            System.Diagnostics.Debug.WriteLine($"CadastrosView: MainWindow encontrado, configurando AppConfig...");
            
            // Atualiza o AppConfig estático com os dados da instância
            MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
            
            // Cria um novo ViewModel com o AppConfig correto
            var newVm = new CadastrosViewModel(MainWindowViewModel.Config);
            newVm.CursilhoPadrao = mainVm.CursilhoPadrao;
            DataContext = newVm;
            
            // Escuta mudanças no CursilhoPadrao
            _mainVm = mainVm;
            _mainVmPropertyChangedHandler = (s, e) =>
            {
                if (e.PropertyName == nameof(mainVm.CursilhoPadrao))
                {
                    MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
                    newVm.CursilhoPadrao = mainVm.CursilhoPadrao;
                }
            };
            _mainVm.PropertyChanged += _mainVmPropertyChangedHandler;

            _isConfigured = true;
            
            System.Diagnostics.Debug.WriteLine($"CadastrosView: AppConfig configurado com cursilho: {MainWindowViewModel.Config.CursilhoPadrao?.DescricaoCursilho ?? "NULL"}");
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("CadastrosView: MainWindowViewModel não disponível, mantendo VM fallback");
        }
    }

    private void OnCadastrosViewUnloaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_mainVm != null && _mainVmPropertyChangedHandler != null)
        {
            _mainVm.PropertyChanged -= _mainVmPropertyChangedHandler;
            _mainVmPropertyChangedHandler = null;
            _mainVm = null;
            _isConfigured = false;
        }
    }
}