using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MCC_CUR_NET9.ViewModels.GED;
using System.ComponentModel;

namespace MCC_CUR_NET9.Views.GED
{
    public partial class ResponsaveisView : UserControl
    {
        private bool _isConfigured;
        private MCC_CUR_NET9.ViewModels.MainWindowViewModel? _mainVm;
        private PropertyChangedEventHandler? _mainVmPropertyChangedHandler;

        public ResponsaveisView()
        {
            // Garante DataContext tipado para compiled bindings desde a carga inicial
            DataContext = new ResponsaveisViewModel();
            InitializeComponent();

            // Então tenta configurar o AppConfig quando a view estiver carregada
            this.Loaded += OnResponsaveisViewLoaded;
            this.Unloaded += OnResponsaveisViewUnloaded;
        }
        
        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
        
        private void OnResponsaveisViewLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (_isConfigured)
            {
                // Ao retornar à aba, re-assina eventos do MainWindow e força bindings
                ReattachMainWindowEvents();
                ForceBindingsRefresh();
                return;
            }

            // Agora o MainWindow deve estar completamente inicializado
            if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
                desktop.MainWindow?.DataContext is MCC_CUR_NET9.ViewModels.MainWindowViewModel mainVm &&
                DataContext is ResponsaveisViewModel vm)
            {
                System.Diagnostics.Debug.WriteLine($"ResponsaveisView: MainWindow encontrado, configurando AppConfig...");

                // Atualiza o AppConfig estático com os dados da instância
                ViewModels.MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
                
                // Cria um novo ViewModel com o AppConfig correto
                var newVm = new ResponsaveisViewModel(ViewModels.MainWindowViewModel.Config);
                newVm.CursilhoPadrao = mainVm.CursilhoPadrao; // Sincroniza diretamente
                DataContext = newVm;
                
                // Escuta mudanças no CursilhoPadrao
                _mainVm = mainVm;
                _mainVmPropertyChangedHandler = (s, e) =>
                {
                    if (e.PropertyName == nameof(mainVm.CursilhoPadrao))
                    {
                        ViewModels.MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
                        newVm.CursilhoPadrao = mainVm.CursilhoPadrao;
                    }
                };
                _mainVm.PropertyChanged += _mainVmPropertyChangedHandler;

                _isConfigured = true;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("ResponsaveisView: Não foi possível acessar MainWindowViewModel");
            }
        }

        private void OnResponsaveisViewUnloaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            // Apenas desassina eventos ao sair da árvore visual (troca de aba).
            // NÃO reseta _isConfigured para preservar o ViewModel e estado dos popups.
            if (_mainVm != null && _mainVmPropertyChangedHandler != null)
            {
                _mainVm.PropertyChanged -= _mainVmPropertyChangedHandler;
                _mainVmPropertyChangedHandler = null;
                _mainVm = null;
            }
        }

        private void ReattachMainWindowEvents()
        {
            if (_mainVm == null && DataContext is ResponsaveisViewModel vm)
            {
                if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
                    desktop.MainWindow?.DataContext is ViewModels.MainWindowViewModel mainVm)
                {
                    _mainVm = mainVm;
                    _mainVmPropertyChangedHandler = (s, e) =>
                    {
                        if (e.PropertyName == nameof(mainVm.CursilhoPadrao))
                        {
                            ViewModels.MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
                            vm.CursilhoPadrao = mainVm.CursilhoPadrao;
                        }
                    };
                    _mainVm.PropertyChanged += _mainVmPropertyChangedHandler;
                }
            }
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
            // Toggle DataContext para forçar reavaliação de todos os bindings ao retornar à aba
            var current = DataContext;
            DataContext = null;
            DataContext = current;
            this.InvalidateMeasure();
            this.InvalidateArrange();
        }
    }
}
