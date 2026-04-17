using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MCC_CUR_NET9.ViewModels.GED;

namespace MCC_CUR_NET9.Views.GED
{
    public partial class ResponsaveisView : UserControl
    {
        public ResponsaveisView()
        {
            InitializeComponent();

            // Primeiro cria o ViewModel com fallback
            var vm = new ResponsaveisViewModel();
            DataContext = vm;

            // Então tenta configurar o AppConfig quando a view estiver carregada
            this.Loaded += OnResponsaveisViewLoaded;
        }
        
        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
        
        private void OnResponsaveisViewLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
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
                mainVm.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(mainVm.CursilhoPadrao))
                    {
                        ViewModels.MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
                        newVm.CursilhoPadrao = mainVm.CursilhoPadrao;
                    }
                };
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("ResponsaveisView: Não foi possível acessar MainWindowViewModel");
            }
        }

        private void FiltroEquipe_Checked(object? sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is string tag && DataContext is ResponsaveisViewModel vm)
            {
                vm.FiltroEquipe = tag;
            }
        }
    }
}
