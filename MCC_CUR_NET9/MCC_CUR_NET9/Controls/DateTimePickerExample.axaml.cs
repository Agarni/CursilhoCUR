using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Controls;

namespace MCC_CUR_NET9.Controls;

public partial class DateTimePickerExample : UserControl
{
    public DateTimePickerExample()
    {
        InitializeComponent();
        
        // Define um DataContext de exemplo
        DataContext = new DateTimePickerExampleViewModel();
    }
}

/// <summary>
/// ViewModel de exemplo para demonstrar o binding
/// </summary>
public class DateTimePickerExampleViewModel : INotifyPropertyChanged
{
    private DateTime? _dataNascimento = new DateTime(1990, 5, 15);
    private DateTime? _dataAtual = DateTime.Now;
    
    public DateTime? DataNascimento
    {
        get => _dataNascimento;
        set
        {
            if (_dataNascimento != value)
            {
                _dataNascimento = value;
                OnPropertyChanged();
            }
        }
    }
    
    public DateTime? DataAtual
    {
        get => _dataAtual;
        set
        {
            if (_dataAtual != value)
            {
                _dataAtual = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
