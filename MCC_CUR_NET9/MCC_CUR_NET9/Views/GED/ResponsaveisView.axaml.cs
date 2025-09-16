using Avalonia.Controls;

namespace MCC_CUR_NET9.Views.GED
{
    public partial class ResponsaveisView : UserControl
    {
        public ResponsaveisView()
        {
            InitializeComponent();
            // Tenta obter o MainWindowViewModel do DataContext do MainWindow
            if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
                desktop.MainWindow?.DataContext is MCC_CUR_NET9.ViewModels.MainWindowViewModel mainVm)
            {
                if (this.DataContext is MCC_CUR_NET9.ViewModels.GED.ResponsaveisViewModel respVm)
                {
                    respVm.CursilhoPadrao = mainVm.CursilhoPadrao;
                    mainVm.PropertyChanged += (s, e) =>
                    {
                        if (e.PropertyName == nameof(mainVm.CursilhoPadrao))
                        {
                            respVm.CursilhoPadrao = mainVm.CursilhoPadrao;
                        }
                    };
                }
            }
        }
    }
}
