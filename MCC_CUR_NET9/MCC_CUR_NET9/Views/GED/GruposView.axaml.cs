using Avalonia.Controls;
using MCC_CUR_NET9.ViewModels.Cadastros;
using System.ComponentModel;

namespace MCC_CUR_NET9.Views.GED
{
    public partial class GruposView : UserControl
    {
        private bool _isConfigured;
        private MCC_CUR_NET9.ViewModels.MainWindowViewModel? _mainVm;
        private PropertyChangedEventHandler? _mainVmPropertyChangedHandler;

        public GruposView()
        {
            // Garante DataContext tipado para compiled bindings desde a carga inicial
            DataContext = new GruposViewModel();
            InitializeComponent();
            
            // Então tenta configurar o AppConfig quando a view estiver carregada
            this.Loaded += OnGruposViewLoaded;
            this.Unloaded += OnGruposViewUnloaded;
        }
        
        private void OnGruposViewLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (_isConfigured)
            {
                return;
            }

            // Agora o MainWindow deve estar completamente inicializado
            if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
                desktop.MainWindow?.DataContext is MCC_CUR_NET9.ViewModels.MainWindowViewModel mainVm &&
                DataContext is GruposViewModel vm)
            {
                System.Diagnostics.Debug.WriteLine($"GruposView: MainWindow encontrado, configurando AppConfig...");
                
                // Atualiza o AppConfig estático com os dados da instância
                MCC_CUR_NET9.ViewModels.MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
                
                // Cria um novo ViewModel com o AppConfig correto
                var newVm = new GruposViewModel(MCC_CUR_NET9.ViewModels.MainWindowViewModel.Config);
                DataContext = newVm;
                
                // Escuta mudanças no CursilhoPadrao
                _mainVm = mainVm;
                _mainVmPropertyChangedHandler = (s, e) =>
                {
                    if (e.PropertyName == nameof(mainVm.CursilhoPadrao))
                    {
                        MCC_CUR_NET9.ViewModels.MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
                        newVm.CursilhoPadrao = mainVm.CursilhoPadrao;
                    }
                };
                _mainVm.PropertyChanged += _mainVmPropertyChangedHandler;

                _isConfigured = true;
                
                System.Diagnostics.Debug.WriteLine($"GruposView: AppConfig configurado com cursilho: {MCC_CUR_NET9.ViewModels.MainWindowViewModel.Config.CursilhoPadrao?.DescricaoCursilho ?? "NULL"}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("GruposView: Não foi possível acessar MainWindowViewModel");
            }
        }

        private void OnGruposViewUnloaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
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
}
