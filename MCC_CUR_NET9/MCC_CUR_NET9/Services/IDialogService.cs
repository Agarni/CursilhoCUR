namespace MCC_CUR_NET9.Services;

/// <summary>
/// Serviço de diálogos modais modernos para confirmações e mensagens.
/// </summary>
public interface IDialogService
{
    /// <summary>
    /// Exibe um diálogo de confirmação moderno.
    /// Retorna true se confirmado, false se cancelado.
    /// </summary>
    Task<bool> ShowConfirmDialogAsync(string title, string message, string confirmText = "Confirmar", string cancelText = "Cancelar");

    /// <summary>
    /// Exibe um diálogo informativo (apenas OK).
    /// </summary>
    Task ShowMessageDialogAsync(string title, string message);

    /// <summary>
    /// Exibe um diálogo de aviso (apenas OK, ícone amarelo).
    /// </summary>
    Task ShowWarningDialogAsync(string title, string message);

    /// <summary>
    /// Exibe um diálogo de erro (apenas OK, ícone vermelho).
    /// </summary>
    Task ShowErrorDialogAsync(string title, string message);
}
