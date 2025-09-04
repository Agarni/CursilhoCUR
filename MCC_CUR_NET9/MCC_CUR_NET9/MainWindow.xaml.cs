using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using MCC_CUR_NET9.Views;
using MCC_CUR_NET9.ViewModels;

namespace MCC_CUR_NET9;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly IServiceProvider _serviceProvider;

    public MainWindow(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
    }

    private void NavigationListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ListBox listBox && listBox.SelectedItem is ListBoxItem selectedItem)
        {
            var content = GetContentForSelectedItem(selectedItem);
            ContentArea.Content = content;
        }
    }

    private UIElement? GetContentForSelectedItem(ListBoxItem selectedItem)
    {
        if (selectedItem.Content is StackPanel stackPanel &&
            stackPanel.Children.OfType<TextBlock>().FirstOrDefault() is TextBlock textBlock)
        {
            return textBlock.Text switch
            {
                "Início" => CreateWelcomeContent(),
                "Candidatos" => CreatePlaceholderContent("Gestão de Candidatos", "Em desenvolvimento..."),
                "Responsáveis" => CreatePlaceholderContent("Gestão de Responsáveis", "Em desenvolvimento..."),
                "Grupos" => CreatePlaceholderContent("Gestão de Grupos", "Em desenvolvimento..."),
                "Impressão Crachás" => CreateImpressaoCrachasView(),
                "Relatórios" => CreateImpressoesView(),
                _ => CreateWelcomeContent()
            };
        }

        return CreateWelcomeContent();
    }

    private UIElement CreateWelcomeContent()
    {
        return new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            Children =
            {
                new MaterialDesignThemes.Wpf.PackIcon
                {
                    Kind = MaterialDesignThemes.Wpf.PackIconKind.Church,
                    Width = 64,
                    Height = 64,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Foreground = System.Windows.Media.Brushes.Gray
                },
                new TextBlock
                {
                    Text = "Bem-vindo ao Sistema MCC CUR",
                    Style = (Style)FindResource("MaterialDesignHeadline5TextBlock"),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 16, 0, 8)
                },
                new TextBlock
                {
                    Text = "Selecione uma opção no menu lateral para começar",
                    Style = (Style)FindResource("MaterialDesignBody1TextBlock"),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Foreground = System.Windows.Media.Brushes.Gray
                }
            }
        };
    }

    private UIElement CreatePlaceholderContent(string title, string message)
    {
        return new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            Children =
            {
                new TextBlock
                {
                    Text = title,
                    Style = (Style)FindResource("MaterialDesignHeadline5TextBlock"),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 16)
                },
                new TextBlock
                {
                    Text = message,
                    Style = (Style)FindResource("MaterialDesignBody1TextBlock"),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Foreground = System.Windows.Media.Brushes.Gray
                }
            }
        };
    }

    private UIElement CreateImpressaoCrachasView()
    {
        var view = new ImpressaoCrachasView();
        var viewModel = _serviceProvider.GetRequiredService<ImpressaoCrachasViewModel>();
        view.DataContext = viewModel;
        return view;
    }

    private UIElement CreateImpressoesView()
    {
        var view = new ImpressoesView();
        var viewModel = _serviceProvider.GetRequiredService<ImpressoesViewModel>();
        view.DataContext = viewModel;
        return view;
    }
}