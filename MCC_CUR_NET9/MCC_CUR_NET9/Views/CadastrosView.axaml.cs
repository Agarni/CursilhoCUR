using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MCC_CUR_NET9.ViewModels;

namespace MCC_CUR_NET9.Views;

public partial class CadastrosView : UserControl
{
    public CadastrosView()
    {
        AvaloniaXamlLoader.Load(this);
        
        // Primeiro cria o ViewModel com fallback
        var vm = new CadastrosViewModel();
        DataContext = vm;
        
        // Então tenta configurar o AppConfig quando a view estiver carregada
        this.Loaded += OnCadastrosViewLoaded;
    }
    
    private void OnCadastrosViewLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        // Agora o MainWindow deve estar completamente inicializado
        if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
            desktop.MainWindow?.DataContext is MCC_CUR_NET9.ViewModels.MainWindowViewModel mainVm &&
            DataContext is CadastrosViewModel vm)
        {
            System.Diagnostics.Debug.WriteLine($"CadastrosView: MainWindow encontrado, configurando AppConfig...");
            
            // Atualiza o AppConfig estático com os dados da instância
            MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
            
            // Cria um novo ViewModel com o AppConfig correto
            var newVm = new CadastrosViewModel(MainWindowViewModel.Config);
            DataContext = newVm;
            
            // Escuta mudanças no CursilhoPadrao
            mainVm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(mainVm.CursilhoPadrao))
                {
                    MainWindowViewModel.Config.CursilhoPadrao = mainVm.CursilhoPadrao;
                    newVm.CursilhoPadrao = mainVm.CursilhoPadrao;
                }
            };
            
            System.Diagnostics.Debug.WriteLine($"CadastrosView: AppConfig configurado com cursilho: {MainWindowViewModel.Config.CursilhoPadrao?.DescricaoCursilho ?? "NULL"}");
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("CadastrosView: Não foi possível acessar MainWindowViewModel");
        }
    }
}