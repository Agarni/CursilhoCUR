using CommunityToolkit.Mvvm.ComponentModel;

namespace MCC_CUR_NET9.ViewModels.GED;

public abstract partial class BaseGedCrudViewModel<T> : ObservableObject where T : class
{
    [ObservableProperty]
    private bool _showDeleteConfirm;

    [ObservableProperty]
    private bool _showDeleteBlocked;

    [ObservableProperty]
    private string _deleteBlockedMessage = string.Empty;

    [ObservableProperty]
    private string _pendingDeleteName = string.Empty;

    protected T? _pendingDelete;

    protected virtual void ResetCrudState()
    {
        ShowDeleteConfirm = false;
        ShowDeleteBlocked = false;
        DeleteBlockedMessage = string.Empty;
        PendingDeleteName = string.Empty;
        _pendingDelete = null;
    }
}
