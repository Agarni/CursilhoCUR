using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using MCC_CUR_NET9.ViewModels;

namespace MCC_CUR_NET9.Views;

public partial class ImportacaoView : UserControl
{
    public ImportacaoView()
    {
        DataContext = new ImportacaoViewModel();
        InitializeComponent();
        this.AttachedToVisualTree += OnAttachedToVisualTree;
    }

    private async void OnAttachedToVisualTree(object? sender, Avalonia.VisualTreeAttachmentEventArgs e)
    {
        if (DataContext is ImportacaoViewModel vm)
        {
            await vm.CarregarCursilhos();
        }
    }

    private async void OnSelecionarArquivoClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Selecionar planilha Excel",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Excel Files") { Patterns = new[] { "*.xlsx", "*.xls" } }
            }
        });

        if (files.Count > 0)
        {
            var vm = DataContext as ImportacaoViewModel;
            if (vm != null)
            {
                vm.ArquivoSelecionado = files[0].Path.LocalPath;
            }
        }
    }
}

