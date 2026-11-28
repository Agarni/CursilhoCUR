using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Threading;

namespace MCC_CUR_NET9.Controls;

public static class PopupInicio
{
    public static readonly AttachedProperty<bool> AtivoProperty =
        AvaloniaProperty.RegisterAttached<Control, bool>("Ativo", typeof(PopupInicio));

    static PopupInicio()
    {
        AtivoProperty.Changed.AddClassHandler<Control>((controle, _) =>
        {
            controle.PropertyChanged -= AoAlterarPropriedade;
            if (GetAtivo(controle))
                controle.PropertyChanged += AoAlterarPropriedade;
        });
    }

    public static bool GetAtivo(Control controle) => controle.GetValue(AtivoProperty);
    public static void SetAtivo(Control controle, bool valor) => controle.SetValue(AtivoProperty, valor);

    private static void AoAlterarPropriedade(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (sender is not Control controle || e.Property != Visual.IsVisibleProperty || !controle.IsVisible)
            return;

        Dispatcher.UIThread.Post(() =>
        {
            if (!controle.IsVisible || !GetAtivo(controle)) return;
            foreach (var abas in controle.GetLogicalDescendants().OfType<TabControl>())
                abas.SelectedIndex = 0;
            foreach (var rolagem in controle.GetLogicalDescendants().OfType<ScrollViewer>())
                rolagem.Offset = default;
        }, DispatcherPriority.Loaded);
    }
}
