using CommunityToolkit.Mvvm.ComponentModel;
using MCC_CUR_NET9.Views.GED;
using System.Collections.ObjectModel;
using System.Linq;

namespace MCC_CUR_NET9.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public class GedNavigationItem
    {
        public required string Icon { get; init; }
        public required string Label { get; init; }
        public required System.Action Execute { get; init; }
    }

    [ObservableProperty]
    private object? _gedContent;

    [ObservableProperty]
    private GedNavigationItem? _selectedGedNavigationItem;

    public ObservableCollection<GedNavigationItem> GedNavigationItems { get; }

    public MainWindowViewModel()
    {
        GedNavigationItems = new ObservableCollection<GedNavigationItem>
        {
            new() { Icon = "👤", Label = "Responsáveis", Execute = () => GedContent = new ResponsaveisView() },
            new() { Icon = "👥", Label = "Grupos", Execute = () => GedContent = new GruposView() },
            new() { Icon = "💬", Label = "Mensagens", Execute = () => GedContent = new MensagensView() },
            new() { Icon = "📅", Label = "Cursilho", Execute = () => GedContent = new CursilhoView() }
        };

        SelectedGedNavigationItem = GedNavigationItems.FirstOrDefault();
    }

    partial void OnSelectedGedNavigationItemChanged(GedNavigationItem? value)
    {
        value?.Execute();
    }
}
