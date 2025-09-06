using System;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MCC_CUR_NET9.ViewModels;

public partial class ExemploDatePickerComboCalendarViewModel : ObservableObject
{
    [ObservableProperty]
    private DateTime? dataSelecionada = DateTime.Today;
}
