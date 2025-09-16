using Avalonia.Controls;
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
        
        private void OnResponsaveisViewLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            // Agora o MainWindow deve estar completamente inicializado
            if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
                desktop.MainWindow?.DataContext is MCC_CUR_NET9.ViewModels.MainWindowViewModel mainVm &&
                DataContext is ResponsaveisViewModel vm)
            {
                System.Diagnostics.Debug.WriteLine($"ResponsaveisView: MainWindow encontrado, configurando AppConfig...");
                
                // Atualiza o AppConfig estático com os dados da instância
                MCC_CUR_NET9.ViewModels.MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
                
                // Cria um novo ViewModel com o AppConfig correto
                var newVm = new ResponsaveisViewModel(MCC_CUR_NET9.ViewModels.MainWindowViewModel.Config);
                newVm.CursilhoPadrao = mainVm.CursilhoPadrao; // Sincroniza diretamente
                DataContext = newVm;
                
                // Escuta mudanças no CursilhoPadrao
                mainVm.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(mainVm.CursilhoPadrao))
                    {
                        MCC_CUR_NET9.ViewModels.MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
                        newVm.CursilhoPadrao = mainVm.CursilhoPadrao;
                    }
                };
                
                System.Diagnostics.Debug.WriteLine($"ResponsaveisView: AppConfig configurado com cursilho: {MCC_CUR_NET9.ViewModels.MainWindowViewModel.Config.CursilhoPadrao?.DescricaoCursilho ?? "NULL"}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("ResponsaveisView: Não foi possível acessar MainWindowViewModel");
            }
        }
    }
}
