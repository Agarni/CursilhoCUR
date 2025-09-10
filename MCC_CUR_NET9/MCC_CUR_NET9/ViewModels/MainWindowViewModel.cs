using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Controls;
using MCC_CUR_NET9.Views.GED;
using System;

namespace MCC_CUR_NET9.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private object? gedContent;

    public MainWindowViewModel()
    {
        GedContent = new ResponsaveisView();
    }

    [RelayCommand]
    private void ShowResponsaveis() => GedContent = new ResponsaveisView();
    [RelayCommand]
    private void ShowGrupos() => GedContent = new GruposView();
    [RelayCommand]
    private void ShowMensagens() => GedContent = new MensagensView();
    [RelayCommand]
    private void ShowCursilho() => GedContent = new CursilhoView();
}
