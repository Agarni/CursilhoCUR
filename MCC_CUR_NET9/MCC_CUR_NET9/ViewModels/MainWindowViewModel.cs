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
        public required Action Execute { get; init; }
    }

    [ObservableProperty]
    private object? _gedContent;

    [ObservableProperty]
    private GedNavigationItem? _selectedGedNavigationItem;

    public ObservableCollection<GedNavigationItem> GedNavigationItems { get; }

    private ResponsaveisView? _responsaveisView;
    private GruposView? _gruposView;
    private MensagensView? _mensagensView;
    private CursilhosView? _cursilhosView;

    public MainWindowViewModel()
    {
        GedNavigationItems =
        [
            new()
            {
                Icon = "Account", Label = "Responsáveis",
                Execute = () => GedContent = _responsaveisView ??= new ResponsaveisView()
            },
            new()
            {
                Icon = "AccountMultiple", Label = "Grupos",
                Execute = () => GedContent = _gruposView ??= new GruposView()
            },
            new()
            {
                Icon = "Forum", Label = "Mensagens",
                Execute = () => GedContent = _mensagensView ??= new MensagensView()
            },
            new()
            {
                Icon = "Calendar", Label = "Cursilho",
                Execute = () => GedContent = _cursilhosView ??= new CursilhosView()
            }
        ];

        SelectedGedNavigationItem = GedNavigationItems.FirstOrDefault();
    }

    partial void OnSelectedGedNavigationItemChanged(GedNavigationItem? value)
    {
        value?.Execute();
    }
}
