using Avalonia.Controls;

namespace MCC_CUR_NET9.Views.GED
{
    public partial class GruposView : UserControl
    {
        public GruposView()
        {
            InitializeComponent();
            // Tenta obter o MainWindowViewModel do DataContext do MainWindow
            if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop &&
                desktop.MainWindow?.DataContext is MCC_CUR_NET9.ViewModels.MainWindowViewModel mainVm)
            {
                if (this.DataContext is MCC_CUR_NET9.ViewModels.GED.GruposViewModel gruposVm)
                {
                    gruposVm.CursilhoPadrao = mainVm.CursilhoPadrao;
                    mainVm.PropertyChanged += (s, e) =>
                    {
                        if (e.PropertyName == nameof(mainVm.CursilhoPadrao))
                        {
                            gruposVm.CursilhoPadrao = mainVm.CursilhoPadrao;
                        }
                    };
                }
            }
        }
    }
}
