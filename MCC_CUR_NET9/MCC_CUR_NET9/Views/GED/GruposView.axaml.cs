using Avalonia.Controls;
using MCC_CUR_NET9.ViewModels.Cadastros;

namespace MCC_CUR_NET9.Views.GED
{
    public partial class GruposView : UserControl
    {
        public GruposView()
        {
            InitializeComponent();
            
            // Primeiro cria o ViewModel com fallback
            var vm = new GruposViewModel();
            DataContext = vm;
            
            // Então tenta configurar o AppConfig quando a view estiver carregada
            this.Loaded += OnGruposViewLoaded;
        }
        
        private void OnGruposViewLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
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
                mainVm.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(mainVm.CursilhoPadrao))
                    {
                        MCC_CUR_NET9.ViewModels.MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
                        newVm.CursilhoPadrao = mainVm.CursilhoPadrao;
                    }
                };
                
                System.Diagnostics.Debug.WriteLine($"GruposView: AppConfig configurado com cursilho: {MCC_CUR_NET9.ViewModels.MainWindowViewModel.Config.CursilhoPadrao?.DescricaoCursilho ?? "NULL"}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("GruposView: Não foi possível acessar MainWindowViewModel");
            }
        }
    }
}
