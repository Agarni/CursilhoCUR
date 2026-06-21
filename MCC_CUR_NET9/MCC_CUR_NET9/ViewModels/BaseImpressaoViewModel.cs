using CommunityToolkit.Mvvm.ComponentModel;
using MCC_CUR_NET9.Dados;
using MCC_CUR_NET9.Models;
using MCC_CUR_NET9.Services;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace MCC_CUR_NET9.ViewModels;

public abstract partial class BaseImpressaoViewModel : ObservableObject
{
    protected readonly IPdfReportService PdfService;
    protected readonly IPdfExportService ExportService;

    protected BaseImpressaoViewModel()
    {
        PdfService = ServiceLocator.GetService<IPdfReportService>();
        ExportService = ServiceLocator.GetService<IPdfExportService>();
    }

    protected void ShowNotification(string title, string message)
    {
        Debug.WriteLine($"[{title}] {message}");
    }

    protected async Task<List<Candidato>> LoadCandidatosDoBancoAsync()
    {
        using var context = new CursilhoDbContext();

        var cursilhoPadraoId = MainWindowViewModel.Config.CursilhoPadrao?.CursilhoId;

        IQueryable<Candidato> query = context.Candidatos
            .AsNoTrackingWithIdentityResolution()
            .Include(c => c.Cursilho)
                .ThenInclude(cursilho => cursilho.Cidade)
            .Include(c => c.Cursilho)
                .ThenInclude(cursilho => cursilho.Responsaveis)
                    .ThenInclude(responsavel => responsavel.Cidade)
            .Include(c => c.Grupo)
                .ThenInclude(grupo => grupo.Responsaveis)
            .Include(c => c.CandidatoCidade);

        if (cursilhoPadraoId.HasValue)
        {
            query = query.Where(c => c.CursilhoId == cursilhoPadraoId.Value);
        }

        var candidatos = await query
            .OrderBy(c => c.Grupo.Nome)
            .ThenBy(c => c.Nome)
            .ToListAsync();

        Debug.WriteLine($"Carregados {candidatos.Count} candidatos do banco para geração de relatório");

        return candidatos;
    }

    protected async Task<List<Responsavel>> LoadResponsaveisDoBancoAsync()
    {
        using var context = new CursilhoDbContext();

        var cursilhoPadraoId = MainWindowViewModel.Config.CursilhoPadrao?.CursilhoId;

        IQueryable<Responsavel> query = context.Responsaveis
            .AsNoTrackingWithIdentityResolution()
            .Include(r => r.Cursilho)
            .Include(r => r.Cidade);

        if (cursilhoPadraoId.HasValue)
        {
            query = query.Where(r => r.CursilhoId == cursilhoPadraoId.Value);
        }

        var responsaveis = await query
            .OrderBy(r => r.Nome)
            .ToListAsync();

        Debug.WriteLine($"Carregados {responsaveis.Count} responsáveis do banco para geração de relatório");

        return responsaveis;
    }
}
