using System;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CursilhoCUR.ViewModels;

public partial class ExemploDatePickerComboCalendarViewModel : ObservableObject
{
    [ObservableProperty]
    private DateTime? dataSelecionada = DateTime.Today;
}
