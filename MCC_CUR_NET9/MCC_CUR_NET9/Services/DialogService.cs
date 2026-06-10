using Avalonia.Controls.ApplicationLifetimes;
using MCC_CUR_NET9.Views.Dialogs;

namespace MCC_CUR_NET9.Services;

public class DialogService : IDialogService
{
    public async Task<bool> ShowConfirmDialogAsync(string title, string message, string confirmText = "Confirmar", string cancelText = "Cancelar")
    {
        var dialog = new ModernDialogWindow
        {
            Title = title,
            Message = message,
            ConfirmText = confirmText,
            CancelText = cancelText,
            ShowCancel = true,
            DialogIcon = ModernDialogIcon.Question
        };

        return await ShowModernDialogAsync(dialog);
    }

    public async Task ShowMessageDialogAsync(string title, string message)
    {
        var dialog = new ModernDialogWindow
        {
            Title = title,
            Message = message,
            ConfirmText = "OK",
            ShowCancel = false,
            DialogIcon = ModernDialogIcon.Info
        };

        await ShowModernDialogAsync(dialog);
    }

    public async Task ShowWarningDialogAsync(string title, string message)
    {
        var dialog = new ModernDialogWindow
        {
            Title = title,
            Message = message,
            ConfirmText = "OK",
            ShowCancel = false,
            DialogIcon = ModernDialogIcon.Warning
        };

        await ShowModernDialogAsync(dialog);
    }

    public async Task ShowErrorDialogAsync(string title, string message)
    {
        var dialog = new ModernDialogWindow
        {
            Title = title,
            Message = message,
            ConfirmText = "OK",
            ShowCancel = false,
            DialogIcon = ModernDialogIcon.Error
        };

        await ShowModernDialogAsync(dialog);
    }

    private static async Task<bool> ShowModernDialogAsync(ModernDialogWindow dialog)
    {
        var mainWindow = GetMainWindow();
        if (mainWindow != null)
        {
            await dialog.ShowDialog(mainWindow);
        }
        else
        {
            dialog.WindowStartupLocation = Avalonia.Controls.WindowStartupLocation.CenterScreen;
            dialog.Show();
            await dialog.Result;
        }

        return await dialog.Result;
    }

    private static Avalonia.Controls.Window? GetMainWindow()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow;
        }
        return null;
    }
}
