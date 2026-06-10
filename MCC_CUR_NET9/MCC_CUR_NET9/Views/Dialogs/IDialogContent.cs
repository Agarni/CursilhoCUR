namespace MCC_CUR_NET9.Views.Dialogs;

/// <summary>
/// Interface que um UserControl de conteúdo de diálogo deve implementar
/// para que o DialogService possa receber o resultado do fechamento.
/// </summary>
public interface IDialogContent
{
    /// <summary>
    /// Action chamada pelo conteúdo do diálogo para fechar a janela.
    /// Parâmetro: true = confirmou/salvou, false = cancelou.
    /// </summary>
    Action<bool>? CloseAction { get; set; }
}
