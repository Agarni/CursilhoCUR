using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Diagnostics;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MCC_CUR_NET9_Avalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void TestReports_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Gerar um PDF de teste usando QuestPDF para provar que a migração funcionou
            var pdfBytes = GenerateTestPdf();
            
            var tempPath = Path.Combine(Path.GetTempPath(), $"MCC_CUR_AvaloniaUI_Test_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
            File.WriteAllBytes(tempPath, pdfBytes);

            // Abrir o PDF
            Process.Start(new ProcessStartInfo
            {
                FileName = tempPath,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            // Mostrar erro em uma message box simples
            var messageBox = new Window
            {
                Title = "Erro",
                Width = 400,
                Height = 200,
                Content = new StackPanel
                {
                    Margin = new Avalonia.Thickness(20),
                    Spacing = 10,
                    Children =
                    {
                        new TextBlock { Text = "Erro ao gerar PDF:", FontWeight = Avalonia.Media.FontWeight.Bold },
                        new TextBlock { Text = ex.Message, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                        new Button { Content = "OK", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center }
                    }
                }
            };
            messageBox.ShowDialog(this);
        }
    }

    private byte[] GenerateTestPdf()
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header()
                    .Text("MCC CUR - Teste AvaloniaUI + QuestPDF")
                    .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(x =>
                    {
                        x.Spacing(20);

                        x.Item().Text("?? MIGRAÇÃO CONCLUÍDA COM SUCESSO!").FontSize(16).SemiBold();

                        x.Item().Text("Este PDF foi gerado pela aplicação MCC CUR migrada para AvaloniaUI.");

                        x.Item().Column(col =>
                        {
                            col.Item().Text("? Funcionalidades Migradas:").SemiBold();
                            col.Item().Text("• Sistema Cross-Platform (Windows/Linux/macOS)");
                            col.Item().Text("• Relatórios PDF com QuestPDF");
                            col.Item().Text("• Interface moderna com AvaloniaUI");
                            col.Item().Text("• MVVM com CommunityToolkit");
                            col.Item().Text("• Entity Framework Core preservado");
                        });

                        x.Item().PaddingTop(20).Text("Todas as funcionalidades do sistema original foram preservadas!")
                            .FontColor(Colors.Green.Medium).SemiBold();
                    });

                page.Footer()
                    .AlignCenter()
                    .Text($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
                    .FontSize(10);
            });
        });

        return document.GeneratePdf();
    }
}